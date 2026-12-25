using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// AR账户扩展配置
    /// </summary>
    public class AR_PROFILE : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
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
        public string arp_unloco { get; set; }

        [MaxLength(200)]
        public string arp_account_group { get; set; }

        [MaxLength(200)]
        public string arp_account_relationship { get; set; }

        [MaxLength(200)]
        public string arp_category { get; set; }

        [MaxLength(200)]
        public string arp_pay_to_override { get; set; }

        [MaxLength(10)]
        public string arp_multi_currency_pay { get; set; }

        [MaxLength(10)]
        public string arp_tax { get; set; }

        [Precision(18, 5)]
        public decimal? arp_adjusted_credit_limit { get; set; }

        [MaxLength(10)]
        public string arp_use_settlement_group_limit { get; set; }

        [MaxLength(10)]
        public string arp_credit_approved { get; set; }

        [MaxLength(10)]
        public string arp_credit_on_hold { get; set; }

        [MaxLength(200)]
        public string arp_review_due { get; set; }

        [MaxLength(200)]
        public string ar_settlement_group { get; set; }

        [MaxLength(200)]
        public string ar_debtor_group { get; set; }

        [MaxLength(200)]
        public string arp_std_terms { get; set; }

        [MaxLength(200)]
        public string arp_dsb_terms { get; set; }

        [MaxLength(200)]
        public string arp_dsb_as_std_under { get; set; }

        [MaxLength(10)]
        public string arp_statement_pack { get; set; }

        [MaxLength(10)]
        public string arp_whs_inwards { get; set; }

        [MaxLength(10)]
        public string arp_whs_out { get; set; }

        [MaxLength(200)]
        public string arp_whs_calc_method { get; set; }

        [MaxLength(200)]
        public string arp_agreed_payment_method { get; set; }

        public int is_active { get; set; }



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
