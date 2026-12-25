using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// AR账龄汇总
    /// </summary>
    public class AR_AGING_SUMMARY : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string tth_pk { get; set; }

        [MaxLength(200)]
        public string org_detail { get; set; }

        /// <summary>
        /// 导入批次号，用于周期去重清理
        /// </summary>
        [MaxLength(50)]
        public string import_batch_no { get; set; }

        [MaxLength(200)]
        public string aas_account_code { get; set; }

        [MaxLength(200)]
        public string aas_invoice_currency { get; set; }

        [MaxLength(200)]
        public string aas_local_currency { get; set; }

        [Precision(18, 5)]
        public decimal? aas_exchange_rate { get; set; }

        [MaxLength(50)]
        public string aas_aging_method { get; set; }

        [MaxLength(50)]
        public string aas_period { get; set; }

        [Precision(18, 5)]
        public decimal? aas_invoice_amount { get; set; }

        [Precision(18, 5)]
        public decimal? aas_current_inv { get; set; }

        [Precision(18, 5)]
        public decimal? aas_1_period_inv { get; set; }

        [Precision(18, 5)]
        public decimal? aas_2_period_inv { get; set; }

        [Precision(18, 5)]
        public decimal? aas_3_period_inv { get; set; }

        [Precision(18, 5)]
        public decimal? aas_3plus_period_inv { get; set; }

        [Precision(18, 5)]
        public decimal? aas_not_due_inv { get; set; }

        [Precision(18, 5)]
        public decimal? aas_current_local { get; set; }

        [Precision(18, 5)]
        public decimal? aas_1_period_local { get; set; }

        [Precision(18, 5)]
        public decimal? aas_2_period_local { get; set; }

        [Precision(18, 5)]
        public decimal? aas_3_period_local { get; set; }

        [Precision(18, 5)]
        public decimal? aas_3plus_period_local { get; set; }

        [Precision(18, 5)]
        public decimal? aas_not_due_local { get; set; }

        [Precision(18, 5)]
        public decimal? aas_local_equivalent { get; set; }

        [Precision(18, 5)]
        public decimal? aas_overdue_inv { get; set; }

        [Precision(18, 5)]
        public decimal? aas_overdue_local { get; set; }

        /// <summary>
        /// 账户名称（代理名称）
        /// </summary>
        [MaxLength(200)]
        public string aas_account_name { get; set; }

        /// <summary>
        /// 发票号/交易号
        /// </summary>
        [MaxLength(200)]
        public string aas_invoice_no { get; set; }

        /// <summary>
        /// Job Number（工作号）
        /// </summary>
        [MaxLength(200)]
        public string aas_job_number { get; set; }

        /// <summary>
        /// House Ref（提单号）
        /// </summary>
        [MaxLength(200)]
        public string aas_house_ref { get; set; }

        /// <summary>
        /// 发票日期
        /// </summary>
        public DateTime? aas_invoice_date { get; set; }

        /// <summary>
        /// 到期日
        /// </summary>
        public DateTime? aas_due_date { get; set; }

        /// <summary>
        /// 账龄天数（当前日期 - 发票日期）
        /// </summary>
        public int? aas_aging_days { get; set; }

        /// <summary>
        /// 账龄区间：current / period1 / period2 / period3
        /// </summary>
        [MaxLength(50)]
        public string aas_aging_bucket { get; set; }

        /// <summary>
        /// 分支机构代码（如 SHA）
        /// </summary>
        [MaxLength(50)]
        public string aas_branch { get; set; }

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
