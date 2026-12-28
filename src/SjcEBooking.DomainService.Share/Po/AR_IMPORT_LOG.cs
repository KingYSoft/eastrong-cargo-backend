using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Abp.Auditing;
using Abp.Domain.Entities.Auditing;
using Microsoft.EntityFrameworkCore;

namespace SjcEBooking.DomainService.Share.Po
{
    /// <summary>
    /// AR报表上传历史记录 - 每次上传操作记录一条
    /// 字段对应上传历史截图: WEEK, UPLOAD DATE, MAIN DETAILS, STATEMENT, OUTSTANDING AR, NET AR&AP, DETAIL ROWS, OPERATOR
    /// </summary>
    public class AR_IMPORT_LOG : AuditedEntity<long>, IPk, ICreateUser, ILastModifyUser
    {
        [Comment("GUID PK")]
        [MaxLength(36)]
        public string pk { get; set; }

        /// <summary>
        /// 导入批次号（每次上传唯一）
        /// 组织头PK，用于组织隔离筛选
        /// </summary>
        [MaxLength(200)]
        public string org_header { get; set; }

        /// <summary>
        /// </summary>
        [MaxLength(50)]
        public string import_batch_no { get; set; }

        /// <summary>
        /// WEEK - 导入年份（如2026）
        /// </summary>
        public int? import_year { get; set; }

        /// <summary>
        /// WEEK - ISO周数（1-53）
        /// </summary>
        public int? import_week { get; set; }

        /// <summary>
        /// UPLOAD DATE - 上传日期时间
        /// </summary>
        public DateTime? upload_date { get; set; }

        /// <summary>
        /// MAIN DETAILS - 行数（null=未上传，有值=已上传的数据行数）
        /// </summary>
        public int? main_details_rows { get; set; }

        /// <summary>
        /// STATEMENT - 行数（null=未上传，有值=已上传的数据行数）
        /// </summary>
        public int? statement_rows { get; set; }

        /// <summary>
        /// OUTSTANDING AR - 行数（null=未上传，有值=已上传的数据行数）
        /// </summary>
        public int? outstanding_ar_rows { get; set; }

        /// <summary>
        /// NET AR&AP - 行数（null=未上传，有值=已上传的数据行数）
        /// </summary>
        public int? net_ar_ap_rows { get; set; }

        /// <summary>
        /// DETAIL ROWS - 总明细行数（4个文件行数之和）
        /// </summary>
        public int? detail_rows { get; set; }

        /// <summary>
        /// OPERATOR - 操作员
        /// </summary>
        [MaxLength(200)]
        public string operator_name { get; set; }

        /// <summary>
        /// 导入状态: success / failed / partial
        /// </summary>
        [MaxLength(20)]
        public string import_status { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        [MaxLength(2000)]
        public string error_message { get; set; }

        /// <summary>
        /// 1: active, 0: inactive
        /// </summary>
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