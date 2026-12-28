using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// AR结算组定义
    /// </summary>
    public class AR_SETTLEMENT_GROUP : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string asg_code { get; set; }

        [MaxLength(200)]
        public string asg_name { get; set; }

        [Precision(18, 5)]
        public decimal? asg_credit_limit { get; set; }

        [Precision(18, 5)]
        public decimal? asg_temp_credit_increase { get; set; }

        [MaxLength(200)]
        public string asg_temp_credit_increase_expiry { get; set; }

        [Precision(18, 5)]
        public decimal? asg_adjusted_credit_limit { get; set; }

        public int is_active { get; set; }

        [MaxLength(200)]
        public string sys_company { get; set; }



        [MaxLength(200)]
        public string create_user { get; set; }

        [DisableAuditing]
        [MaxLength(200)]
        public string last_modify_user { get; set; }

        [DisableAuditing]
        public new DateTime? LastModificationTime { get; set; }

        [DisableAuditing]
        public new long? LastModifierUserId { get; set; }
    }
}
