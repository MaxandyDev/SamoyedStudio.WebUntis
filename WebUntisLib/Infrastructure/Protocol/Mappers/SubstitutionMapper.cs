using System.Collections.Generic;
using WebUntis.Domain.Entities;
using WebUntis.Domain.Enums;
using WebUntis.Infrastructure.Protocol.Dtos;

namespace WebUntis.Infrastructure.Protocol.Mappers
{
    internal static class SubstitutionMapper
    {
        public static Substitution Map(SubstitutionDto dto)
        {
            return new Substitution(
                ParseType(dto.Type),
                dto.LessonId,
                ApiDateTimeParser.ParseDate(dto.Date),
                ApiDateTimeParser.ParseTime(dto.StartTime),
                ApiDateTimeParser.ParseTime(dto.EndTime),
                MapElementRefs(dto.Klassen),
                MapElementRefs(dto.Teachers),
                MapElementRefs(dto.Subjects),
                MapElementRefs(dto.Rooms),
                dto.Text,
                MapReschedule(dto.Reschedule));
        }

        private static List<SubstitutionElementRef> MapElementRefs(List<ElementRefDto> refs)
        {
            var result = new List<SubstitutionElementRef>();
            if (refs == null) return result;
            foreach (var r in refs)
                result.Add(new SubstitutionElementRef(r.Id ?? 0, r.Name, r.ExternalKey, r.OrgId, r.OrgName, r.OrgExternalKey));
            return result;
        }

        private static RescheduleInfo MapReschedule(RescheduleDto dto)
        {
            if (dto == null) return null;
            return new RescheduleInfo(ApiDateTimeParser.ParseDate(dto.Date), ApiDateTimeParser.ParseTime(dto.StartTime), ApiDateTimeParser.ParseTime(dto.EndTime));
        }

        private static ESubstitutionType ParseType(string raw)
        {
            switch (raw)
            {
                case "cancel": return ESubstitutionType.Cancel;
                case "subst":  return ESubstitutionType.Subst;
                case "add":    return ESubstitutionType.Add;
                case "shift":  return ESubstitutionType.Shift;
                case "rmchg":  return ESubstitutionType.Rmchg;
                case "rmlk":   return ESubstitutionType.Rmlk;
                case "bs":     return ESubstitutionType.Bs;
                case "oh":     return ESubstitutionType.Oh;
                case "sb":     return ESubstitutionType.Sb;
                case "other":  return ESubstitutionType.Other;
                case "free":   return ESubstitutionType.Free;
                case "exam":   return ESubstitutionType.Exam;
                case "ac":     return ESubstitutionType.Ac;
                case "holi":   return ESubstitutionType.Holi;
                case "stxt":   return ESubstitutionType.Stxt;
                default:       return ESubstitutionType.Unknown;
            }
        }
    }
}
