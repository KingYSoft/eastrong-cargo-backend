using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// 对账单生成记录
    /// </summary>
    public class SOA_RECORD : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string org_detail { get; set; }

        [MaxLength(200)]
        public string org_header { get; set; }

        /// <summary>
        /// 导入批次号，用于周期去重清理
        /// </summary>
        [MaxLength(50)]
        public string import_batch_no { get; set; }

        [MaxLength(200)]
        public string soa_account { get; set; }

        [MaxLength(200)]
        public string soa_currency { get; set; }

        [MaxLength(200)]
        public string soa_date { get; set; }

        [MaxLength(200)]
        public string soa_cutoff_date { get; set; }

        [MaxLength(200)]
        public string soa_std_terms { get; set; }

        [MaxLength(200)]
        public string soa_dsb_terms { get; set; }

        [Precision(18, 5)]
        public decimal? soa_total_balance { get; set; }

        [Precision(18, 5)]
        public decimal? soa_overdue_amount { get; set; }

        public int soa_page_count { get; set; }

        [MaxLength(200)]
        public string soa_bank_swift { get; set; }

        [MaxLength(200)]
        public string soa_bank_account { get; set; }

        [MaxLength(200)]
        public string soa_bank_name { get; set; }

        [MaxLength(200)]
        public string soa_bank_pay_ref { get; set; }

        [MaxLength(500)]
        public string soa_mail_payment_address { get; set; }

        [MaxLength(20)]
        public string soa_status { get; set; }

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
