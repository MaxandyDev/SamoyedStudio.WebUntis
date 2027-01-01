using System.Reflection;
using System.Reflection.Emit;

namespace WebUntis.Tests.Architecture
{
    /// <summary>Finds all types of the library that a type uses, including those used only inside method bodies.</summary>
    internal static class DependencyScanner
    {
        private const BindingFlags Members = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
                                             | BindingFlags.Static | BindingFlags.DeclaredOnly;

        private static readonly Dictionary<short, OpCode> OpCodesByValue = typeof(OpCodes).GetFields()
            .Select(f => (OpCode)f.GetValue(null)).ToDictionary(o => o.Value);

        public static IEnumerable<Type> FindDependencies(Type type)
        {
            var found = new HashSet<Type>();

            Add(found, type.BaseType);
            foreach (Type i in type.GetInterfaces()) Add(found, i);
            foreach (FieldInfo f in type.GetFields(Members)) Add(found, f.FieldType);
            foreach (PropertyInfo p in type.GetProperties(Members)) Add(found, p.PropertyType);
            foreach (MethodInfo m in type.GetMethods(Members)) { Add(found, m.ReturnType); AddBody(found, m); }
            foreach (ConstructorInfo c in type.GetConstructors(Members)) AddBody(found, c);

            return found.Where(t => t.Assembly == type.Assembly && t != type);
        }

        private static void Add(HashSet<Type> found, Type type)
        {
            if (type == null || type.IsGenericParameter) return;
            if (type.HasElementType) { Add(found, type.GetElementType()); return; }
            if (type.IsGenericType)
            {
                foreach (Type argument in type.GetGenericArguments()) Add(found, argument);
                type = type.GetGenericTypeDefinition();
            }
            found.Add(type);
        }

        private static void AddBody(HashSet<Type> found, MethodBase method)
        {
            foreach (ParameterInfo p in method.GetParameters()) Add(found, p.ParameterType);

            MethodBody body = method.GetMethodBody();
            if (body == null) return;

            foreach (LocalVariableInfo local in body.LocalVariables) Add(found, local.LocalType);
            foreach (ExceptionHandlingClause clause in body.ExceptionHandlingClauses)
                if (clause.Flags == ExceptionHandlingClauseOptions.Clause) Add(found, clause.CatchType);

            byte[] il = body.GetILAsByteArray();
            Type[] typeArguments = method.DeclaringType.IsGenericType ? method.DeclaringType.GetGenericArguments() : null;
            Type[] methodArguments = method.IsGenericMethod ? method.GetGenericArguments() : null;

            for (int i = 0; i < il.Length;)
            {
                short value = il[i++];
                if (value == 0xFE) value = unchecked((short)(0xFE00 | il[i++]));
                OpCode code = OpCodesByValue[value];

                if (code.OperandType is OperandType.InlineMethod or OperandType.InlineField or OperandType.InlineType or OperandType.InlineTok)
                {
                    MemberInfo member = method.Module.ResolveMember(BitConverter.ToInt32(il, i), typeArguments, methodArguments);
                    Add(found, member as Type ?? member.DeclaringType);
                    if (member is MethodBase { IsGenericMethod: true } generic)
                        foreach (Type argument in generic.GetGenericArguments()) Add(found, argument);
                }

                i += code.OperandType switch
                {
                    OperandType.InlineNone => 0,
                    OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                    OperandType.InlineVar => 2,
                    OperandType.InlineI8 or OperandType.InlineR => 8,
                    OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(il, i),
                    _ => 4
                };
            }
        }
    }
}
