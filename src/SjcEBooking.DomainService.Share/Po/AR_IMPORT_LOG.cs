using System;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// AR报表上传历史记录
    /// </summary>
    public class AR_IMPORT_LOG : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        [MaxLength(50)]
        public string import_batch_no { get; set; }

        /// <summary>
        /// WEEK: 年份
        /// </summary>
        public int? import_year { get; set; }

        /// <summary>
        /// WEEK: ISO周数
        /// </summary>
        public int? import_week { get; set; }

        /// <summary>
        /// UPLOAD DATE: 上传日期时间
        /// </summary>
        public DateTime? upload_date { get; set; }

        /// <summary>
        /// MAIN DETAILS: 行数(null=未上传)
        /// </summary>
        public int? main_details_rows { get; set; }

        /// <summary>
        /// STATEMENT: 行数(null=未上传)
        /// </summary>
        public int? statement_rows { get; set; }

        /// <summary>
        /// OUTSTANDING AR: 行数(null=未上传)
        /// </summary>
        public int? outstanding_ar_rows { get; set; }

        /// <summary>
        /// NET AR&AP: 行数(null=未上传)
        /// </summary>
        public int? net_ar_ap_rows { get; set; }

        /// <summary>
        /// DETAIL ROWS: 总明细行数
        /// </summary>
        public int? detail_rows { get; set; }

        /// <summary>
        /// OPERATOR: 操作员
        /// </summary>
        [MaxLength(200)]
        public string operator_name { get; set; }

        [MaxLength(20)]
        public string import_status { get; set; }

        [MaxLength(2000)]
        public string error_message { get; set; }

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
