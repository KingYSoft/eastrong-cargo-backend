using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// AR/AP净额抵扣匹配记录
    /// </summary>
    public class NET_AR_AP_MATCHING : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(200)]
        public string ar_tth_pk { get; set; }

        [MaxLength(200)]
        public string ap_tth_pk { get; set; }

        [MaxLength(200)]
        public string nam_ar_account { get; set; }

        [MaxLength(200)]
        public string nam_ap_account { get; set; }

        [MaxLength(200)]
        public string nam_currency { get; set; }

        [Precision(18, 5)]
        public decimal? nam_ar_invoice_amount { get; set; }

        [Precision(18, 5)]
        public decimal? nam_ap_invoice_amount { get; set; }

        [Precision(18, 5)]
        public decimal? nam_net_amount { get; set; }

        [Precision(18, 5)]
        public decimal? nam_ar_exchange_rate { get; set; }

        [Precision(18, 5)]
        public decimal? nam_ap_exchange_rate { get; set; }

        [Precision(18, 5)]
        public decimal? nam_ar_local_amount { get; set; }

        [Precision(18, 5)]
        public decimal? nam_ap_local_amount { get; set; }

        [Precision(18, 5)]
        public decimal? nam_net_local_amount { get; set; }

        [MaxLength(200)]
        public string nam_job_number { get; set; }

        [MaxLength(200)]
        public string nam_house { get; set; }

        [MaxLength(200)]
        public string nam_master { get; set; }

        [MaxLength(200)]
        public string nam_transport_mode { get; set; }

        [MaxLength(200)]
        public string nam_flight_vessel_voyage { get; set; }

        /// <summary>
        /// 预计开船/离港时间
        /// </summary>
        public DateTime? nam_etd { get; set; }

        /// <summary>
        /// 开票日期
        /// </summary>
        public DateTime? nam_invoice_date { get; set; }

        /// <summary>
        /// 运输/业务类型（如 INV）
        /// </summary>
        [MaxLength(50)]
        public string nam_type { get; set; }

        /// <summary>
        /// 交易号/关联单据号
        /// </summary>
        [MaxLength(200)]
        public string nam_transaction_no { get; set; }

        [MaxLength(20)]
        public string nam_match_status { get; set; }

        [MaxLength(200)]
        public string nam_match_date { get; set; }

        [MaxLength(200)]
        public string sys_company { get; set; }

        /// <summary>
        /// 导入批次号，用于周期去重清理
        /// </summary>
        [MaxLength(50)]
        public string import_batch_no { get; set; }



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
