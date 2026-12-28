using Abp.EntityFrameworkCore;
using Facade.Dapper.SqlServer;
using Microsoft.EntityFrameworkCore;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.SqlServer.EntityFrameworkCore
{
  public static class SjcEBookingSqlServerDbContextHelper
  {
    public static void Build(ModelBuilder builder)
    {

      // table 配置
      builder.HasSequence<long>("seq_s");
      builder.HasSequence<long>("seq_shipment");
      builder.HasSequence<long>("seq_approve");

      #region  EBOOKING
      builder.Entity<EBOOKING_SYS_USER>(t =>
      {
        var t_table_name = nameof(EBOOKING_SYS_USER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("EBooking User");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active, a.Id })
                  .HasDatabaseName("IX_ebooking_sys_user_active_id");
        t.HasIndex(a => new { a.login_name })
                  .HasDatabaseName("IX_ebooking_sys_user_login_name");
        t.HasIndex(a => new { a.email_address })
                  .HasDatabaseName("IX_ebooking_sys_user_email_address");
        t.HasIndex(a => new { a.is_active, a.login_name, a.Id })
                  .HasDatabaseName("IX_ebooking_sys_user_active_login_name_id");
        t.HasIndex(a => new { a.is_active, a.email_address, a.Id })
                  .HasDatabaseName("IX_ebooking_sys_user_active_email_address_id");
        t.HasIndex(a => new { a.pk, a.is_active, a.can_login })
                  .HasDatabaseName("IX_sys_user_pk_active_login")
                  .IncludeProperties(a => new { a.email_address, a.full_name });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.can_login).HasDefaultValue(1);
        t.Property(a => a.is_admin).HasDefaultValue(0);
        t.Property(a => a.password_never_expire).HasDefaultValue(0);
        t.Property(a => a.is_robot).HasDefaultValue(0);
        t.Property(a => a.is_two_factor_authentication_enabled).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<EBOOKING_SYS_GROUP>(t =>
      {
        var t_table_name = nameof(EBOOKING_SYS_GROUP).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking group");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active, a.Id })
                  .HasDatabaseName("IX_ebooking_sys_group_active_id");
        t.HasIndex(a => new { a.is_active, a.code, a.Id })
                  .HasDatabaseName("IX_ebooking_sys_group_active_code_id");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_admin).HasDefaultValue("N");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<EBOOKING_SYS_GROUP_USER>(t =>
      {
        var t_table_name = nameof(EBOOKING_SYS_GROUP_USER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking group user");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.group_pk, a.user_pk })
                  .HasDatabaseName("IX_sys_group_user_group_user");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
      });
      builder.Entity<EBOOKING_SYS_GROUP_PERMISSION_NAME>(t =>
      {
        var t_table_name = nameof(EBOOKING_SYS_GROUP_PERMISSION_NAME).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("group permission");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.group_pk });
        t.HasIndex(a => new { a.permission_name });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
      });
      builder.Entity<EBOOKING_BKG_BOOKING>(t =>
      {
        var t_table_name = nameof(EBOOKING_BKG_BOOKING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking booking");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.bkg_is_cancelled });
        t.HasIndex(a => new { a.bkg_is_cancelled, a.bkg_is_forward_registered });
        t.HasIndex(a => new { a.CreationTime });
        t.HasIndex(a => new { a.bkg_etd });
        t.HasIndex(a => new { a.bkg_eta });
        t.HasIndex(a => new { a.bkg_is_deactive });
        t.HasIndex(a => new { a.bkg_org_header_pk, a.bkg_is_cancelled })
                  .HasDatabaseName("IX_ebooking_bkg_booking_org_header_pk_cancelled");
        t.HasIndex(a => new { a.bkg_status });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.bkg_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.bkg_is_forward_registered).HasDefaultValue(0);
        t.Property(a => a.bkg_is_split_shipment).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");

      });
      builder.Entity<EBOOKING_WHS_ORDER>(t =>
      {
        var t_table_name = nameof(EBOOKING_WHS_ORDER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking whs order");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.wso_is_cancelled });
        t.HasIndex(a => new { a.wso_is_cancelled, a.wso_org_header_pk });
        t.HasIndex(a => new { a.wso_status });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.wso_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.wso_is_split).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");

      });

      builder.Entity<EBOOKING_WHS_ORDER_ITEM>(t =>
      {
        var t_table_name = nameof(EBOOKING_WHS_ORDER_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking whs order item");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.woi_parent_id, a.woi_parent_table });
        t.HasIndex(a => new { a.woi_org_header_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.woi_is_palletization).HasDefaultValue(0);
        t.Property(a => a.woi_is_battery_included).HasDefaultValue(0);
        t.Property(a => a.woi_is_dg).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<EBOOKING_WHS_ORDER_ADDRESS>(t =>
      {
        var t_table_name = nameof(EBOOKING_WHS_ORDER_ADDRESS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs order address");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.wso_is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.wso_is_active).HasDefaultValue(1);
        t.Property(a => a.wso_sequence).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<EBOOKING_SYS_USER_WAREHOUSE>(t =>
      {
        var t_table_name = nameof(EBOOKING_SYS_USER_WAREHOUSE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking user related warehouse");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.user_pk });
        t.HasIndex(a => new { a.warehouse_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<EBOOKING_JOB_DOC_DATA>(t =>
      {
        var t_table_name = nameof(EBOOKING_JOB_DOC_DATA).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking job doc data");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.parent_table, a.related_key });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<EBOOKING_SYS_USER_PARTY_GROUP>(t =>
      {
        var t_table_name = nameof(EBOOKING_SYS_USER_PARTY_GROUP).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking user party group");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.user_pk });
        t.HasIndex(a => new { a.group_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });
      builder.Entity<EBOOKING_PARTY_GROUP>(t =>
      {
        var t_table_name = nameof(EBOOKING_PARTY_GROUP).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking party group");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.code });
        t.HasIndex(a => new { a.role_type });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<EBOOKING_PARTY_GROUP_ORG>(t =>
      {
        var t_table_name = nameof(EBOOKING_PARTY_GROUP_ORG).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking user party group");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.org_header_pk });
        t.HasIndex(a => new { a.group_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });
      builder.Entity<EBOOKING_PARTY_GROUP_LINK>(t =>
      {
        var t_table_name = nameof(EBOOKING_PARTY_GROUP_LINK).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking user party group");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.agent_group_pk });
        t.HasIndex(a => new { a.consignee_group_pk });
        t.HasIndex(a => new { a.shipper_group_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });
      builder.Entity<EBOOKING_SHIPPER_RELATION>(t =>
      {
        var t_table_name = nameof(EBOOKING_SHIPPER_RELATION).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking shipper relation");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.shipper_org_header_pk, a.is_active });
        t.HasIndex(a => new { a.is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

      });

      builder.Entity<EBOOKING_SHIPPER_RELATION_CONSIGNEE>(t =>
      {
        var t_table_name = nameof(EBOOKING_SHIPPER_RELATION_CONSIGNEE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking shipper relation consignee");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.shipper_org_header_pk });
        t.HasIndex(a => new { a.consignee_org_header_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
      });

      builder.Entity<EBOOKING_SHIPPER_RELATION_USER>(t =>
      {
        var t_table_name = nameof(EBOOKING_SHIPPER_RELATION_USER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ebooking shipper relation user");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.shipper_org_header_pk });
        t.HasIndex(a => new { a.user_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

      });

      #endregion

      builder.Entity<CON_CONSOL>(t =>
      {
        var t_table_name = nameof(CON_CONSOL).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("consol");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.con_is_cancelled });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.con_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.con_is_hazardous).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });
      builder.Entity<CSL_CON_SHIP>(t =>
      {
        var t_table_name = nameof(CSL_CON_SHIP).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ConShip");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.csl_consol });
        t.HasIndex(a => new { a.csl_shipment });
        t.HasIndex(a => new { a.csl_shipment, a.csl_consol })
                  .HasDatabaseName("IX_csl_con_ship_shipment_consol");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });
      builder.Entity<CSL_CON_BOOKING>(t =>
      {
        var t_table_name = nameof(CSL_CON_BOOKING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ConBooking");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.csl_consol });
        t.HasIndex(a => new { a.csl_booking });
        t.HasIndex(a => new { a.csl_booking, a.csl_consol })
                  .HasDatabaseName("IX_csl_con_ship_booking_consol");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<JCH_JOB_CHARGE>(t =>
      {
        var t_table_name = nameof(JCH_JOB_CHARGE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("JobCharge");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.jch_job })
                  .HasDatabaseName("IX_jch_job_charge_jch_job");
        t.HasIndex(a => new { a.jch_job, a.jch_is_locked, a.jch_line_type })
                  .HasDatabaseName("IX_jch_job_charge_profit_report")
                  .IncludeProperties(a => new { a.jch_home_sell_amt, a.jch_ts_sell_amt, a.jch_home_cost_amt, a.jch_ts_cost_amt });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.jch_is_included_in_profit_share).HasDefaultValue(0);
        t.Property(a => a.jch_is_cost_tax_amount_overridden).HasDefaultValue(0);
        t.Property(a => a.jch_is_ap_cash_advance).HasDefaultValue(0);
        t.Property(a => a.jch_is_ar_cash_advance).HasDefaultValue(0);
        t.Property(a => a.jch_is_spot_cost).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });
      builder.Entity<JOB_JOB>(t =>
      {
        var t_table_name = nameof(JOB_JOB).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("job");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.job_is_active });
        t.HasIndex(a => new { a.job_parent_table_code, a.job_parent_id });
        t.HasIndex(a => new { a.job_branch });
        t.HasIndex(a => new { a.job_company });
        t.HasIndex(a => new { a.job_department });
        t.HasIndex(a => new { a.job_is_active, a.job_parent_table_code, a.job_parent_id, a.job_branch });
        t.HasIndex(a => new { a.job_branch, a.job_parent_table_code, a.job_is_active, a.job_parent_id })
                  .HasDatabaseName("IX_job_job_home_branch_parent");
        t.HasIndex(a => new { a.job_parent_table_code, a.job_parent_id, a.job_branch, a.job_is_active })
                  .HasDatabaseName("IX_job_job_shp_branch_status")
                  .IncludeProperties(a => new { a.job_status, a.job_direction, a.job_open_date });
        t.HasIndex(a => new { a.job_parent_table_code, a.job_parent_id, a.job_department, a.job_is_active })
                  .HasDatabaseName("IX_job_job_shp_department_active")
                  .IncludeProperties(a => new { a.pk });
        t.HasIndex(a => new { a.job_parent_table_code, a.job_parent_id, a.job_is_active, a.CreationTime, a.pk })
                  .HasDatabaseName("IX_job_job_shp_first_job")
                  .IncludeProperties(a => new { a.job_status, a.job_company, a.job_department, a.job_direction, a.job_open_date });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.job_is_active).HasDefaultValue(1);
        t.Property(a => a.job_is_profit_share_posted).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });
      builder.Entity<SHP_SHIPMENT>(t =>
      {
        var t_table_name = nameof(SHP_SHIPMENT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("shipment");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.shp_is_cancelled, a.shp_is_forward_registered });
        t.HasIndex(a => new { a.CreationTime });
        t.HasIndex(a => new { a.shp_etd });
        t.HasIndex(a => new { a.shp_eta });
        t.HasIndex(a => new { a.shp_is_cancelled, a.shp_is_forward_registered, a.Id })
                  .HasDatabaseName("IX_shp_shipment_list_page");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.shp_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.shp_is_direct_booking).HasDefaultValue(0);
        t.Property(a => a.shp_is_forward_registered).HasDefaultValue(0);
        t.Property(a => a.shp_is_split_shipment).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });
      builder.Entity<CTR_CONTAINER>(t =>
      {
        var t_table_name = nameof(CTR_CONTAINER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("container");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.ctr_is_active });
        t.HasIndex(a => new { a.ctr_consol });
        t.HasIndex(a => new { a.ctr_booking });
        t.HasIndex(a => new { a.ctr_shipment });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.ctr_is_active).HasDefaultValue(1).HasComment("1=active, 0=inactive");
        t.Property(a => a.ctr_is_seal_ok).HasDefaultValue(0);
        t.Property(a => a.ctr_is_soc).HasDefaultValue(0);
        t.Property(a => a.ctr_is_damaged).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });
      builder.Entity<ADD_JOB_ADDRESS>(t =>
      {
        var t_table_name = nameof(ADD_JOB_ADDRESS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("job address");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.add_is_active });
        t.HasIndex(a => new { a.add_parent_id, });
        t.HasIndex(a => new { a.add_parent_table_code, });
        t.HasIndex(a => new { a.add_parent_id, a.add_parent_table_code });
        t.HasIndex(a => new { a.add_address_type });
        t.HasIndex(a => new { a.add_is_active, a.add_parent_id, a.add_parent_table_code });
        t.HasIndex(a => new { a.add_parent_table_code, a.add_address_type, a.add_is_active, a.add_parent_id })
                  .HasDatabaseName("IX_add_job_address_shp_name_filter")
                  .IncludeProperties(a => new { a.add_address_name });
        t.HasIndex(a => new { a.add_parent_table_code, a.add_parent_id, a.add_address_type, a.add_is_active, a.Id })
                  .HasDatabaseName("IX_add_job_address_report_first")
                  .IncludeProperties(a => new { a.add_address_code, a.add_address_name });

        t.HasIndex(a => new { a.add_is_active, a.add_parent_id, a.add_parent_table_code, a.add_address_type, a.add_address_code });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.add_is_active).HasDefaultValue(1).HasComment("1=active, 0=inactive");


        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });
      builder.Entity<PAC_JOB_PACKING>(t =>
      {
        var t_table_name = nameof(PAC_JOB_PACKING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("job address");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.pac_is_active });
        t.HasIndex(a => new { a.pac_bkg });
        t.HasIndex(a => new { a.pac_shp });
        t.HasIndex(a => new { a.pac_shp, a.pac_is_active })
                  .HasDatabaseName("IX_pac_job_packing_shp_container")
                  .IncludeProperties(a => new { a.pac_container_type, a.pac_container_count, a.pac_container_num });

        t.HasIndex(a => new { a.pac_e_bkg, a.pac_is_active });
        t.HasIndex(a => new { a.pac_bkg, a.pac_is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.pac_is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<TTH_TRANSACTION_HEADER>(t =>
      {
        var t_table_name = nameof(TTH_TRANSACTION_HEADER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("TransactionHeader");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new
        {
          a.tth_branch,
          a.tth_type,
          a.tth_ledger,
          a.tth_fully_paid_date,
          a.tth_due_date
        })
                  .HasDatabaseName("IX_tth_transaction_header_home_pass_due")
                  .IncludeProperties(a => new { a.tth_home_total, a.tth_is_cancelled });
        t.HasIndex(a => new { a.tth_reference, a.tth_type, a.tth_is_cancelled, a.Id })
                  .HasDatabaseName("IX_tth_transaction_header_void_result_crd")
                  .IncludeProperties(a => new { a.tth_number, a.tth_ledger });
        t.HasIndex(a => new { a.tth_job, a.tth_department, a.tth_ledger, a.Id })
                  .HasDatabaseName("IX_tth_transaction_header_job_dept_ledger")
                  .IncludeProperties(a => new { a.pk, a.tth_is_cancelled, a.tth_number, a.tth_consolidated_invoice_ref });
        t.HasIndex(a => new { a.tth_job, a.tth_is_cancelled, a.tth_type, a.tth_ledger, a.tth_periodic_type })
                  .HasDatabaseName("IX_tth_transaction_header_profit_report")
                  .IncludeProperties(a => new { a.tth_home_total });
        t.HasIndex(a => new { a.tth_department, a.tth_is_cancelled, a.tth_ledger, a.tth_invoice_date, a.pk })
                  .HasDatabaseName("IX_tth_transaction_header_billing_report")
                  .IncludeProperties(a => new
                  {
                    a.tth_job,
                    a.tth_branch,
                    a.tth_billing_party,
                    a.tth_number,
                    a.tth_invoice_currency,
                    a.tth_ts_currency,
                    a.create_user
                  });
        t.HasIndex(a => new { a.tth_tax_invoice_number });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.tth_is_cancelled).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });
      builder.Entity<TTL_TRANSACTION_LINES>(t =>
      {
        var t_table_name = nameof(TTL_TRANSACTION_LINES).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("TransactionLines");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.ttl_job })
                  .HasDatabaseName("IX_ttl_transaction_lines_ttl_job");
        t.HasIndex(a => new { a.ttl_tth, a.ttl_is_cancelled, a.ttl_sequence, a.pk })
                  .HasDatabaseName("IX_ttl_transaction_lines_billing_report")
                  .IncludeProperties(a => new { a.ttl_job, a.ttl_charge_code, a.ttl_home_amount });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.ttl_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.ttl_is_final_charge).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<TTL_TEMP_LINES>(t =>
      {
        var t_table_name = nameof(TTL_TEMP_LINES).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ttl temp lines");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.ttl_branch, a.ttl_is_cancelled, a.ttl_post_date, a.ttl_job })
                  .HasDatabaseName("IX_ttl_temp_lines_home_draft_bill");
        t.HasIndex(a => new { a.ttl_job, a.ttl_department, a.ttl_line_type, a.ttl_tth, a.ttl_post_date, a.Id })
                  .HasDatabaseName("IX_ttl_temp_lines_job_dept_draft")
                  .IncludeProperties(a => new { a.ttl_temp_number, a.ttl_consolidated_invoice_ref, a.ttl_is_cancelled });
        t.HasIndex(a => new { a.ttl_job, a.ttl_is_cancelled, a.ttl_line_type, a.ttl_tth })
                  .HasDatabaseName("IX_ttl_temp_lines_profit_report")
                  .IncludeProperties(a => new { a.job_charge_pk, a.ttl_home_amount });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.ttl_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.ttl_is_final_charge).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<SYS_BRANCH>(t =>
      {
        var t_table_name = nameof(SYS_BRANCH).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("Branch");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<SYS_COMPANY>(t =>
      {
        var t_table_name = nameof(SYS_COMPANY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("Company");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_gst_registered).HasDefaultValue(0);
        t.Property(a => a.is_gst_cash_basis).HasDefaultValue(0);
        t.Property(a => a.is_withholding_tax).HasDefaultValue(0);
        t.Property(a => a.is_withholding_tax_cash_basis).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<SYS_DEPT>(t =>
      {
        var t_table_name = nameof(SYS_DEPT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("Dept");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<SYS_USER>(t =>
      {
        var t_table_name = nameof(SYS_USER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("User");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.pk, a.is_active, a.can_login })
                  .HasDatabaseName("IX_sys_user_pk_active_login")
                  .IncludeProperties(a => new { a.email_address, a.full_name });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.can_login).HasDefaultValue(1);
        t.Property(a => a.is_admin).HasDefaultValue(0);
        t.Property(a => a.password_never_expire).HasDefaultValue(0);
        t.Property(a => a.is_robot).HasDefaultValue(0);
        t.Property(a => a.is_sales_rep).HasDefaultValue(0);
        t.Property(a => a.is_two_factor_authentication_enabled).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<ORG_HEADER>(t =>
      {
        var t_table_name = nameof(ORG_HEADER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("Org Header");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.org_is_active });
        t.HasIndex(a => new { a.org_is_consignee });
        t.HasIndex(a => new { a.org_is_consignor });
        t.HasIndex(a => new { a.org_is_active, a.org_code })
                  .HasDatabaseName("IX_org_header_org_is_active_org_code")
                  .IncludeProperties(a => new
                  {
                    a.pk,
                    a.org_full_name,
                    a.org_is_consignor,
                    a.org_is_consignee,
                    a.org_is_forwarder,
                    a.org_is_shipping_line
                  });
        t.HasIndex(a => new { a.org_is_active, a.org_full_name })
                  .HasDatabaseName("IX_org_header_active_full_name")
                  .IncludeProperties(a => new
                  {
                    a.pk,
                    a.org_code
                  });
        t.HasIndex(a => new { a.org_is_active, a.org_is_shipping_line, a.org_code })
                  .HasDatabaseName("IX_org_header_active_shipping_line_code")
                  .IncludeProperties(a => new
                  {
                    a.org_full_name
                  });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.org_is_active).HasDefaultValue(1);
        t.Property(a => a.org_is_consignee).HasDefaultValue(0);
        t.Property(a => a.org_is_consignor).HasDefaultValue(0);
        t.Property(a => a.org_is_transport_client).HasDefaultValue(0);
        t.Property(a => a.org_is_warehouse_client).HasDefaultValue(0);
        t.Property(a => a.org_is_forwarder).HasDefaultValue(0);
        t.Property(a => a.org_is_shipping_provider).HasDefaultValue(0);
        t.Property(a => a.org_is_air_cto).HasDefaultValue(0);
        t.Property(a => a.org_is_sea_cto).HasDefaultValue(0);
        t.Property(a => a.org_is_air_line).HasDefaultValue(0);
        t.Property(a => a.org_is_broker).HasDefaultValue(0);
        t.Property(a => a.org_is_container_yard).HasDefaultValue(0);
        t.Property(a => a.org_is_local_transport).HasDefaultValue(0);
        t.Property(a => a.org_is_shipping_line).HasDefaultValue(0);
        t.Property(a => a.org_is_container_leasing_company).HasDefaultValue(0);
        t.Property(a => a.org_is_global_account).HasDefaultValue(0);
        t.Property(a => a.org_is_national_account).HasDefaultValue(0);
        t.Property(a => a.org_is_temp_account).HasDefaultValue(0);
        t.Property(a => a.org_is_distribution_centre).HasDefaultValue(0);
        t.Property(a => a.org_is_vgm_contractor).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<ORG_ADDRESS>(t =>
      {
        var t_table_name = nameof(ORG_ADDRESS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("Org Address");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.org_header });
        t.HasIndex(a => new { a.org_header, a.is_active, a.address_type })
                  .HasDatabaseName("IX_org_address_org_header_is_active_address_type");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<ORG_DETAIL>(t =>
      {
        var t_table_name = nameof(ORG_DETAIL).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("Org Detail");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.org_header });
        t.HasIndex(a => new { a.org_header, a.is_active })
                  .HasDatabaseName("IX_org_detail_org_header_is_active");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_debtor).HasDefaultValue(0);
        t.Property(a => a.is_creditor).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<CURRENCY>(t =>
      {
        var t_table_name = nameof(CURRENCY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("currency");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_system).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });
      builder.Entity<ORG_CONTACT>(t =>
      {
        var t_table_name = nameof(ORG_CONTACT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("Org Contact");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.org_header });
        t.HasIndex(a => new { a.org_header, a.is_active })
                  .HasDatabaseName("IX_org_contact_org_header_is_active");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });


      builder.Entity<SERVICE_LEVEL>(t =>
      {
        var t_table_name = nameof(SERVICE_LEVEL).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("service level");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<PACKAGE_TYPE>(t =>
      {
        var t_table_name = nameof(PACKAGE_TYPE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("package type");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<RL_PORT_CODE>(t =>
      {
        var t_table_name = nameof(RL_PORT_CODE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("port code");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.rl_is_active).HasDefaultValue(1);
        t.Property(a => a.rl_has_airport).HasDefaultValue(0);
        t.Property(a => a.rl_has_seaport).HasDefaultValue(0);
        t.Property(a => a.rl_has_rail).HasDefaultValue(0);
        t.Property(a => a.rl_has_terminal).HasDefaultValue(0);

        // t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        // t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        // t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        // t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });


      builder.Entity<TAK_SHIP_BUSINESS>(t =>
      {
        var t_table_name = nameof(TAK_SHIP_BUSINESS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ship business");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<TAK_SHIP_BUSINESS_DETAILS>(t =>
      {
        var t_table_name = nameof(TAK_SHIP_BUSINESS_DETAILS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("ship business details");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<ATD_MAPPING_PORT_CODE>(t =>
      {
        var t_table_name = nameof(ATD_MAPPING_PORT_CODE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("atd mapping port code");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        // t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        // t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        // t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        // t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<PO_HEAD>(t =>
      {
        var t_table_name = nameof(PO_HEAD).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("po head");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_priority).HasDefaultValue(0);
        t.Property(a => a.is_released).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<PO_LINE>(t =>
      {
        var t_table_name = nameof(PO_LINE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("po line");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_priority_line).HasDefaultValue(0);
        t.Property(a => a.line_number).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<PO_SUB_LINE>(t =>
      {
        var t_table_name = nameof(PO_SUB_LINE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("po sub line");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.seq_number).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<JOB_PO>(t =>
      {
        var t_table_name = nameof(JOB_PO).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("job po");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.shipment_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<T_BACKGROUND_JOB_INFO>(t =>
      {
        var t_table_name = nameof(T_BACKGROUND_JOB_INFO).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("background job");
              });

        t.HasIndex(a => new { a.exec_env });
        t.HasIndex(a => new { a.next_try_time });
        t.HasIndex(a => new { a.try_count });
        t.HasIndex(a => new { a.is_abandoned });
        t.HasIndex(a => new { a.priority });

        t.Property(a => a.is_abandoned).HasDefaultValue(0);
        t.Property(a => a.next_try_time).HasDefaultValueSql("getutcdate()");
        t.Property(a => a.priority).HasDefaultValue(15);
        t.Property(a => a.try_count).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        // t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        // t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });


      builder.Entity<CONF_NOTICE_TRIGGER>(t =>
      {
        var t_table_name = nameof(CONF_NOTICE_TRIGGER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("notice trigger config");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_send_message).HasDefaultValue("N");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.has_enable).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<DSN_NOTICE>(t =>
      {
        var t_table_name = nameof(DSN_NOTICE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("dsn notice");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.user_id).HasDefaultValue(0);
        t.Property(a => a.sys_id).HasDefaultValue(0);
        t.Property(a => a.first_read_date).HasDefaultValue(null);
        t.Property(a => a.status).HasDefaultValue("N");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<DIC_NOTICE_TYPE_KIND>(t =>
      {
        var t_table_name = nameof(DIC_NOTICE_TYPE_KIND).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("dic notice type kind");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.sort).HasDefaultValue(0);
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.has_enable).HasDefaultValue(1);

        // t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        // t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        // t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        // t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });


      builder.Entity<JOB_EVENT_TASK>(t =>
      {
        var t_table_name = nameof(JOB_EVENT_TASK).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("job event task");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.sort).HasDefaultValue(0);
        t.Property(a => a.event_date).HasDefaultValue(null);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<JOB_EVENT_STATUS>(t =>
      {
        var t_table_name = nameof(JOB_EVENT_STATUS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("job event status");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.event_date).HasDefaultValue(null);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<DIC_EVENT_CODE>(t =>
      {
        var t_table_name = nameof(DIC_EVENT_CODE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("dic event code");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.has_enable).HasDefaultValue(1);
        t.Property(a => a.sort).HasDefaultValue(0);

        // t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        // t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        // t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        // t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<JOB_E_DOCS>(t =>
      {
        var t_table_name = nameof(JOB_E_DOCS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("edoc");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.ttl_invoice_type, a.ttl_line_type, a.ttl_invoice_number, a.department_pk, a.branch_pk })
          .HasDatabaseName("ix_job_e_docs_invoice_lookup");
        t.HasIndex(a => new { a.ref_no });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.received_time).HasDefaultValue(null);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<JOB_LOGS>(t =>
      {
        var t_table_name = nameof(JOB_LOGS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("logs");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.event_time).HasDefaultValue(null);
        t.Property(a => a.posted_time).HasDefaultValue(null);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<JOB_NOTES>(t =>
      {
        var t_table_name = nameof(JOB_NOTES).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("notes");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.parent_table, a.related_key });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<JOB_DOC_DATA>(t =>
      {
        var t_table_name = nameof(JOB_DOC_DATA).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("job doc data");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.parent_table, a.related_key });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_GROUP>(t =>
      {
        var t_table_name = nameof(SYS_GROUP).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("group");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_admin).HasDefaultValue("N");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_GROUP_USER>(t =>
      {
        var t_table_name = nameof(SYS_GROUP_USER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("group user");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.group_pk, a.user_pk })
                  .HasDatabaseName("IX_sys_group_user_group_user");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        // t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        // t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        // t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        // t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_GROUP_PERMISSION>(t =>
      {
        var t_table_name = nameof(SYS_GROUP_PERMISSION).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("group permission");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.dept_pk, a.is_allow, a.group_pk })
                  .HasDatabaseName("IX_sys_group_permission_dept_allow_group");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        // t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        // t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        // t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        // t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_GROUP_PERMISSION_NAME>(t =>
      {
        var t_table_name = nameof(SYS_GROUP_PERMISSION_NAME).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("group permission name");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.group_permission_pk, a.permission_name })
                  .HasDatabaseName("IX_sys_group_permission_name_permission");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        // t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        // t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        // t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        // t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });


      builder.Entity<SYS_COMPANY_ANNOUNCEMENT>(t =>
      {
        var t_table_name = nameof(SYS_COMPANY_ANNOUNCEMENT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("company announcement");
              });
        t.HasIndex(a => new { a.pk });

        t.HasIndex(a => new { a.an_status, a.an_type, a.an_publish_time });
        t.HasIndex(a => new { a.an_status, a.an_publish_time });
        t.HasIndex(a => new { a.an_is_top, a.an_publish_time });
        t.HasIndex(a => new { a.an_expire_time });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.an_type).HasDefaultValue(1);
        t.Property(a => a.an_priority).HasDefaultValue(1);
        t.Property(a => a.an_target_audience).HasDefaultValue(0);
        t.Property(a => a.an_view_count).HasDefaultValue(0);
        t.Property(a => a.an_is_top).HasDefaultValue(0);
        t.Property(a => a.an_status).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<DIC_CHARGE_CODE>(t =>
      {
        var t_table_name = nameof(DIC_CHARGE_CODE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("dic charge code");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.print_sequence).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<PUB_HOLIDAY>(t =>
      {
        var t_table_name = nameof(PUB_HOLIDAY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("publick holiday");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue("Y");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<BKG_BOOKING>(t =>
      {
        var t_table_name = nameof(BKG_BOOKING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("booking");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.bkg_is_cancelled });
        t.HasIndex(a => new { a.bkg_is_cancelled, a.bkg_is_forward_registered });
        t.HasIndex(a => new { a.CreationTime });
        t.HasIndex(a => new { a.bkg_etd });
        t.HasIndex(a => new { a.bkg_eta });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.bkg_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.bkg_is_forward_registered).HasDefaultValue(0);
        t.Property(a => a.bkg_is_split_shipment).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<FAV_MENU>(t =>
      {
        var t_table_name = nameof(FAV_MENU).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("favorite menu");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
        // t.Property(a => a.DeleterUserId).HasDefaultValue(null).HasComment("Deleter User");
        // t.Property(a => a.DeletionTime).HasDefaultValue(null).HasComment("Deletion Time");
        // t.Property(a => a.IsDeleted).HasDefaultValue(false).HasComment("1=Deleted");

        // t.HasIndex(a => new { a.IsDeleted });
      });

      builder.Entity<AIRLINES>(t =>
      {
        var t_table_name = nameof(AIRLINES).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("airlines");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active, a.two_character_code })
                  .HasDatabaseName("IX_airlines_active_two_character_code")
                  .IncludeProperties(a => new
                  {
                    a.airline_name1
                  });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<BANK>(t =>
      {
        var t_table_name = nameof(BANK).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("bank");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<COMMODITY>(t =>
      {
        var t_table_name = nameof(COMMODITY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("commodities");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.is_forwarding).HasDefaultValue("N");
        t.Property(a => a.is_shipping).HasDefaultValue("N");
        t.Property(a => a.is_hazardous).HasDefaultValue("N");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<CONTAINER_TYPE>(t =>
      {
        var t_table_name = nameof(CONTAINER_TYPE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("container type");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.iso).HasDefaultValue(0);
        t.Property(a => a.teu).HasDefaultValue(0M);
        t.Property(a => a.height).HasDefaultValue(0M);
        t.Property(a => a.length).HasDefaultValue(0M);
        t.Property(a => a.width).HasDefaultValue(0M);
        t.Property(a => a.gross_weight).HasDefaultValue(0M);
        t.Property(a => a.tare_weight).HasDefaultValue(0M);
        t.Property(a => a.capacity_m3).HasDefaultValue(0M);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<SHIPPING_LINES>(t =>
      {
        var t_table_name = nameof(SHIPPING_LINES).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("shipping lines");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.is_nvo).HasDefaultValue("N");
        t.Property(a => a.ocean_carrier_messaging).HasDefaultValue("N");
        t.Property(a => a.global_sailing_schedule).HasDefaultValue("N");
        t.Property(a => a.container_automation).HasDefaultValue("N");
        t.Property(a => a.e_si).HasDefaultValue("N");
        t.Property(a => a.e_vgm).HasDefaultValue("N");
        t.Property(a => a.e_so).HasDefaultValue("N");
        t.Property(a => a.e_manifest).HasDefaultValue("N");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<VESSEL_LIST>(t =>
      {
        var t_table_name = nameof(VESSEL_LIST).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("vessel");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      // pdf sequence
      builder.HasSequence<long>("seq_pdf");
      builder.Entity<PDF_TEMPLATE>(t =>
      {
        var t_table_name = nameof(PDF_TEMPLATE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("pdf template");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.template_code, a.branch_pk, a.is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<PDF_TEMPLATE_VERSION>(t =>
      {
        var t_table_name = nameof(PDF_TEMPLATE_VERSION).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("pdf template version");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.template_pk, a.version_no }).IsUnique();
        t.HasIndex(a => new { a.template_pk, a.is_published, a.sort_no })
                  .IsDescending(false, false, true);

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_published).HasDefaultValue("Y");
        t.Property(a => a.sort_no).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<PDF_RENDER_TASK>(t =>
      {
        var t_table_name = nameof(PDF_RENDER_TASK).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("pdf render task");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.business_table, a.business_pk, a.CreationTime })
                  .IsDescending(false, false, true);
        t.HasIndex(a => new { a.template_code, a.status, a.CreationTime })
                  .IsDescending(false, false, true);

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });
      builder.Entity<COUNTRY>(t =>
      {
        var t_table_name = nameof(COUNTRY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("country");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_system).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });
      builder.Entity<ROUTING>(t =>
      {
        var t_table_name = nameof(ROUTING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("routing");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.routing_is_active });
        t.HasIndex(a => new { a.routing_parent_type, a.routing_parent_pk });
        t.HasIndex(a => new { a.routing_parent_type, });
        t.HasIndex(a => new { a.routing_parent_pk });
        t.HasIndex(a => new { a.routing_parent_type, a.routing_parent_pk, a.routing_is_active, a.routing_leg_order })
                  .HasDatabaseName("IX_routing_con_order");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.routing_is_active).HasDefaultValue(1);
        t.Property(a => a.routing_leg_order).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<TAX_ID>(t =>
      {
        var t_table_name = nameof(TAX_ID).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("tax id");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<EXCHANGE_RATE>(t =>
      {
        var t_table_name = nameof(EXCHANGE_RATE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("exchange rate");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.Property<string>("exrate_from_normalized")
                  .HasMaxLength(200)
                  .HasComputedColumnSql("UPPER(LTRIM(RTRIM([exrate_from])))", stored: true);
        t.Property<string>("exrate_to_normalized")
                  .HasMaxLength(200)
                  .HasComputedColumnSql("UPPER(LTRIM(RTRIM([exrate_to])))", stored: true);
        t.Property<System.DateTime?>("exrate_start_datetime")
                  .HasColumnType("datetime2(0)")
                  .HasComputedColumnSql("TRY_CONVERT(datetime2(0), LTRIM(RTRIM([exrate_start])), 120)", stored: true);
        t.Property<System.DateTime?>("exrate_end_datetime")
                  .HasColumnType("datetime2(0)")
                  .HasComputedColumnSql("TRY_CONVERT(datetime2(0), LTRIM(RTRIM([exrate_end])), 120)", stored: true);
        t.HasIndex(
                      "exrate_from_normalized",
                      "exrate_to_normalized",
                      "exrate_start_datetime")
                  .HasDatabaseName("IX_exchange_rate_lookup_active")
                  .HasFilter("[is_active] = 1")
                  .IncludeProperties(
                      "exrate_end_datetime",
                      "exrate_sell_rate",
                      "exrate_from",
                      "exrate_to");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.exrate_is_system).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<JOB_MAWB>(t =>
      {
        var t_table_name = nameof(JOB_MAWB).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("mawb");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.mwb_is_borrowed).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });


      builder.Entity<JOB_APPROVE>(t =>
      {
        var t_table_name = nameof(JOB_APPROVE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("job approve");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.approve_type).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<BAIWANG_INVOICE>(t =>
      {
        var t_table_name = nameof(BAIWANG_INVOICE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("baiwang invoice");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_cancelled });
        t.HasIndex(a => new { a.tth_pk });
        t.HasIndex(a => new { a.tth_pk, a.is_cancelled })
                  .HasDatabaseName("IX_baiwang_invoice_tth_cancelled");
        t.HasIndex(a => new { a.is_red_invoice });
        t.HasIndex(a => new { a.is_transport_inv });
        t.HasIndex(a => new { a.baiwang_consolidated_invoice_ref });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_cancelled).HasDefaultValue(0);
        t.Property(a => a.is_red_invoice).HasDefaultValue(0);
        t.Property(a => a.is_transport_inv).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<BAIWANG_INVOICE_LINES>(t =>
      {
        var t_table_name = nameof(BAIWANG_INVOICE_LINES).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("baiwang invoice lines");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_cancelled });
        t.HasIndex(a => new { a.tth_pk });
        t.HasIndex(a => new { a.baiwang_invoice_pk });
        t.HasIndex(a => new { a.is_merged });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_cancelled).HasDefaultValue(0);
        t.Property(a => a.is_merged).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<BAIWANG_INVOICE_TRANSPORT>(t =>
      {
        var t_table_name = nameof(BAIWANG_INVOICE_TRANSPORT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("baiwang invoice transport");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_cancelled });
        t.HasIndex(a => new { a.baiwang_invoice_pk });
        t.HasIndex(a => new { a.transport_sequence });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_cancelled).HasDefaultValue(0);
        t.Property(a => a.transport_sequence).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<CON_COST>(t =>
      {
        var t_table_name = nameof(CON_COST).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("consol cost");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_cancelled });
        t.HasIndex(a => new { a.job_pk });
        t.HasIndex(a => new { a.con_pk });
        t.HasIndex(a => new { a.job_pk, a.sys_branch, a.is_cancelled, a.consol_cost_owner })
                  .HasDatabaseName("IX_con_cost_billing_summary_lookup")
                  .IncludeProperties(a => new { a.home_sell_amount, a.home_cost_amount });
        t.HasIndex(a => new { a.consol_cost_owner, a.is_cancelled, a.sys_branch, a.sys_department, a.job_pk })
                  .HasDatabaseName("IX_con_cost_profit_report");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_cancelled).HasDefaultValue(0);
        t.Property(a => a.sequence).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<ORG_AR_TERMS>(t =>
      {
        var t_table_name = nameof(ORG_AR_TERMS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("org ar terms");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<WHS_ORDER>(t =>
      {
        var t_table_name = nameof(WHS_ORDER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs order");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.wso_is_cancelled });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.wso_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.wso_is_split).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");

      });

      builder.Entity<WHS_ORDER_ITEM>(t =>
      {
        var t_table_name = nameof(WHS_ORDER_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs order item");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.woi_parent_id, a.woi_parent_table });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.woi_is_palletization).HasDefaultValue(0);
        t.Property(a => a.woi_is_battery_included).HasDefaultValue(0);
        t.Property(a => a.woi_is_dg).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });
      builder.Entity<WHS_PO>(t =>
      {
        var t_table_name = nameof(WHS_PO).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs po");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.wpo_is_cancel });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.wpo_is_cancel).HasDefaultValue(0);
        t.Property(a => a.wpo_is_priority).HasDefaultValue(0);
        t.Property(a => a.wpo_is_released).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");

      });

      builder.Entity<WHS_PO_LINE>(t =>
      {
        var t_table_name = nameof(WHS_PO_LINE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs po line");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.wpl_po });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<JCH_CON_CHARGE>(t =>
      {
        var t_table_name = nameof(JCH_CON_CHARGE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("con charge");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.jch_job, a.jch_line_type })
                  .HasDatabaseName("IX_jch_con_charge_profit_report")
                  .IncludeProperties(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.jch_is_included_in_profit_share).HasDefaultValue(0);
        t.Property(a => a.jch_is_cost_tax_amount_overridden).HasDefaultValue(0);
        t.Property(a => a.jch_is_ap_cash_advance).HasDefaultValue(0);
        t.Property(a => a.jch_is_ar_cash_advance).HasDefaultValue(0);
        t.Property(a => a.jch_is_spot_cost).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<CON_TEMP_LINES>(t =>
      {
        var t_table_name = nameof(CON_TEMP_LINES).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("con temp lines");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.cost_pk });
        t.HasIndex(a => new { a.job_charge_pk });
        t.HasIndex(a => new { a.ttl_is_cancelled });
        t.HasIndex(a => new { a.ttl_is_final_charge });
        t.HasIndex(a => new { a.ttl_tth });
        t.HasIndex(a => new { a.ttl_job });
        t.HasIndex(a => new { a.ttl_branch });
        t.HasIndex(a => new { a.ttl_company });
        t.HasIndex(a => new { a.ttl_job, a.ttl_department, a.ttl_is_cancelled, a.ttl_line_type, a.ttl_tth })
                  .HasDatabaseName("IX_con_temp_lines_profit_report")
                  .IncludeProperties(a => new { a.job_charge_pk, a.ttl_home_amount });
        t.HasIndex(a => new { a.cost_pk, a.job_charge_pk, a.ttl_is_cancelled })
                  .HasDatabaseName("IX_con_temp_lines_billing_summary_lookup")
                  .IncludeProperties(a => new { a.ttl_tth });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.ttl_is_cancelled).HasDefaultValue(0);
        t.Property(a => a.ttl_is_final_charge).HasDefaultValue(0);


        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<ORG_TAX_CODE>(t =>
      {
        var t_table_name = nameof(ORG_TAX_CODE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("con temp lines");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.org_header });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });


      builder.Entity<SUN_TRANSACTION>(t =>
      {
        var t_table_name = nameof(SUN_TRANSACTION).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("sun transaction");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.sun_branch });
        t.HasIndex(a => new { a.sun_parent_id, a.sun_parent_table });
        t.HasIndex(a => new { a.sun_ledger });
        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<SUN_TRANSACTION_LOG>(t =>
      {
        var t_table_name = nameof(SUN_TRANSACTION_LOG).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("sun transaction log");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_success).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<VAT_CHARGE_MAPPING>(t =>
      {
        var t_table_name = nameof(VAT_CHARGE_MAPPING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("vat charge mapping");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.sys_branch });
        t.HasIndex(a => new { a.sys_company });
        t.HasIndex(a => new { a.charge_code_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });


      builder.Entity<WHS_INBOUND>(t =>
      {
        var t_table_name = nameof(WHS_INBOUND).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs inbound");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });
      builder.Entity<WHS_INBOUND_ITEM>(t =>
      {
        var t_table_name = nameof(WHS_INBOUND_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs inbound item");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.parent_id, a.parent_table });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_USER_REFRESH_TOKEN>(t =>
      {
        // refresh token 表用于服务端撤销、轮换和登出失效控制。
        var t_table_name = nameof(SYS_USER_REFRESH_TOKEN).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("user refresh token");
              });
        // token_hash 唯一，避免同一个 refresh token 被重复持久化。
        t.HasIndex(a => a.token_hash).IsUnique();
        // 按用户和过期时间建索引，方便后续查询或清理用户 token。
        t.HasIndex(a => new { a.user_id, a.tenant_id, a.expires_time });
        // 通过 jwt_id 绑定 access token，防止 refresh token 与其他 JWT 串用。
        t.HasIndex(a => a.jwt_id);

        t.Property(a => a.token_hash).IsRequired();
        t.Property(a => a.created_time).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.row_version).IsRowVersion();
      });

      builder.Entity<SUN_PERIOD_MANAGE>(t =>
      {
        var t_table_name = nameof(SUN_PERIOD_MANAGE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("sun period manage");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.close_period });
        t.HasIndex(a => new { a.closing_date });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<GEN_EDI_JSON>(t =>
      {
        var t_table_name = nameof(GEN_EDI_JSON).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("gen edi json");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.parent_id, a.parent_table });
        t.HasIndex(a => new { a.ref_no });
        t.HasIndex(a => new { a.edi_number });
        t.HasIndex(a => new { a.is_auto });
        t.HasIndex(a => new { a.from_docs_edi });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_auto).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });


      builder.Entity<WHS_OUTBOUND>(t =>
      {
        var t_table_name = nameof(WHS_OUTBOUND).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs outbound");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_OUTBOUND_ITEM>(t =>
      {
        var t_table_name = nameof(WHS_OUTBOUND_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs outbound item");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.parent_id, a.parent_table });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_INVENTORY>(t =>
      {
        var t_table_name = nameof(WHS_INVENTORY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs inventory");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_INVENTORY_TRANSACTION>(t =>
      {
        var t_table_name = nameof(WHS_INVENTORY_TRANSACTION).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs inventory transaction");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.inventory_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_MARKET>(t =>
      {
        var t_table_name = nameof(WHS_MARKET).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs market");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_LOAD_PLAN>(t =>
      {
        var t_table_name = nameof(WHS_LOAD_PLAN).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs load plan");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_LOAD_PLAN_ITEM>(t =>
      {
        var t_table_name = nameof(WHS_LOAD_PLAN_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs load plan item");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.load_plan_pk });
        t.HasIndex(a => new { a.inbound_pk });
        t.HasIndex(a => new { a.inbound_item_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_ORDER_CONTAINER>(t =>
      {
        var t_table_name = nameof(WHS_ORDER_CONTAINER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("order container");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_cancel });
        t.HasIndex(a => new { a.whs_order_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_cancel).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_MARKET_PARTY>(t =>
      {
        var t_table_name = nameof(WHS_MARKET_PARTY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("order market party");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.same_as_consignee });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.same_as_consignee).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_MARKET_PARTY_IDENTIFIER>(t =>
      {
        var t_table_name = nameof(WHS_MARKET_PARTY_IDENTIFIER).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("market party identifier");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.is_primary });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_primary).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_CARRIER_SO>(t =>
      {
        var t_table_name = nameof(WHS_CARRIER_SO).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("carrier so");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_CARRIER_SO_ITEM>(t =>
      {
        var t_table_name = nameof(WHS_CARRIER_SO_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("carrier so item");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_CARRIER_SO_MAPPING>(t =>
      {
        var t_table_name = nameof(WHS_CARRIER_SO_MAPPING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("carrier so mapping");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.whs_order_pk });
        t.HasIndex(a => new { a.carrier_so_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_E_DOCS>(t =>
      {
        var t_table_name = nameof(WHS_E_DOCS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs docs");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_ebooking_visible });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_ebooking_visible).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<BAIWANG_ACCOUNT>(t =>
      {
        var t_table_name = nameof(BAIWANG_ACCOUNT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("baiwang account");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.is_production });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);
        t.Property(a => a.is_production).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<ORG_BANK_MAPPING>(t =>
      {
        var t_table_name = nameof(ORG_BANK_MAPPING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("org bank mapping");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.org_code });
        t.HasIndex(a => new { a.bank_code });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_WAREHOUSE>(t =>
      {
        var t_table_name = nameof(WHS_WAREHOUSE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs warehouse");
              });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_WAREHOUSE_DEPT>(t =>
      {
        var t_table_name = nameof(WHS_WAREHOUSE_DEPT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs warehouse dept");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.warehouse_pk });
        t.HasIndex(a => new { a.dept_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
      });

      builder.Entity<WHS_ORDER_ADDRESS>(t =>
      {
        var t_table_name = nameof(WHS_ORDER_ADDRESS).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("whs order address");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.wso_is_active });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.wso_is_active).HasDefaultValue(1);
        t.Property(a => a.wso_sequence).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<JCH_CHARGE_TEMPLATE>(t =>
      {
        var t_table_name = nameof(JCH_CHARGE_TEMPLATE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("jch charge template");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_cancelled });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_cancelled).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<JCH_CHARGE_TEMPLATE_LINE>(t =>
      {
        var t_table_name = nameof(JCH_CHARGE_TEMPLATE_LINE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("jch charge template line");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.charge_template_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<JCH_CHARGE_TEMPLATE_MAP>(t =>
      {
        var t_table_name = nameof(JCH_CHARGE_TEMPLATE_MAP).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("jch charge template map");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.template_pk });
        t.HasIndex(a => new { a.is_public });
        t.HasIndex(a => new { a.dept_pk });
        t.HasIndex(a => new { a.template_pk, a.dept_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_public).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<SYS_USER_RECENT_ITEM>(t =>
      {
        var t_table_name = nameof(SYS_USER_RECENT_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("user recent item");
              });
        t.HasIndex(a => new { a.pk });

        // 数据库最终保证三字段唯一。
        t.HasIndex(x => new { x.user_key, x.related_key, x.parent_table })
            .HasDatabaseName("UX_sys_user_recent_item_user_related_parent");

        // 与每类最近十条的过滤及排序对应。
        t.HasIndex(x => new
        {
          x.user_key,
          x.parent_table,
          x.last_visited_time,
          x.Id
        })
            .IsDescending(false, false, true, true)
            .IncludeProperties(x => new { x.pk, x.related_key })
            .HasDatabaseName("IX_sys_user_recent_item_user_parent_visited");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(x => x.last_visited_time).HasColumnType("datetime2");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_SYS_DICTIONARY_TYPE>(t =>
      {
        var t_table_name = nameof(WHS_SYS_DICTIONARY_TYPE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("sys dictionary type");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_system });
        t.HasIndex(a => new { a.allow_disable });
        t.HasIndex(a => new { a.allow_custom_item });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.sort_order });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(x => x.is_system).HasDefaultValue(0);
        t.Property(x => x.allow_disable).HasDefaultValue(0);
        t.Property(x => x.allow_custom_item).HasDefaultValue(0);
        t.Property(x => x.is_active).HasDefaultValue(1);
        t.Property(x => x.sort_order).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_SYS_DICTIONARY_ITEM>(t =>
      {
        var t_table_name = nameof(WHS_SYS_DICTIONARY_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
              {
                a.HasComment("sys dictionary type item");
              });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_system });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.is_default });
        t.HasIndex(a => new { a.is_editable });
        t.HasIndex(a => new { a.is_deletable });
        t.HasIndex(a => new { a.is_selectable });
        t.HasIndex(a => new { a.sort_order });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(x => x.is_system).HasDefaultValue(0);
        t.Property(x => x.is_active).HasDefaultValue(1);
        t.Property(x => x.is_default).HasDefaultValue(0);
        t.Property(x => x.is_editable).HasDefaultValue(0);
        t.Property(x => x.is_deletable).HasDefaultValue(0);
        t.Property(x => x.is_selectable).HasDefaultValue(0);
        t.Property(x => x.sort_order).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_EMAIL>(t =>
      {
        var t_table_name = nameof(SYS_EMAIL).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("system email");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.status, a.scheduled_at, a.Id })
          .HasDatabaseName("IX_sys_email_status_scheduled_at_id");
        t.HasIndex(a => new { a.company_pk, a.branch_pk, a.dept_pk, a.CreationTime })
          .HasDatabaseName("IX_sys_email_company_branch_dept_creation");
        t.HasIndex(a => new { a.parent_code, a.related_key, a.ref_no })
          .HasDatabaseName("IX_sys_email_parent_code_related_key_ref_no");
        t.HasIndex(a => new { a.parent_code, a.related_key, a.ref_no, a.ref_type })
          .HasDatabaseName("IX_sys_email_parent_code_related_key_ref_no_ref_type");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.status).HasDefaultValue("DRAFT");
        t.Property(a => a.scheduled_at).HasColumnType("datetime2");
        t.Property(a => a.sent_at).HasColumnType("datetime2");
        t.Property(a => a.failed_at).HasColumnType("datetime2");
        t.Property(a => a.last_attempt_at).HasColumnType("datetime2");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_EMAIL_RECIPIENT>(t =>
      {
        var t_table_name = nameof(SYS_EMAIL_RECIPIENT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("system email recipient");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.email_pk, a.recipient_type });
        t.HasIndex(a => new { a.email_address });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_EMAIL_ATTACHMENT>(t =>
      {
        var t_table_name = nameof(SYS_EMAIL_ATTACHMENT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("system email attachment");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.email_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_default_file).HasDefaultValue(0);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });


      builder.Entity<WHS_SO_RELEASE_HISTORY>(t =>
      {
        var t_table_name = nameof(WHS_SO_RELEASE_HISTORY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("system email attachment");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.whs_order_pk });
        t.HasIndex(a => new { a.document_pk });
        t.HasIndex(a => new { a.release_version });
        t.HasIndex(a => new { a.is_latest });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_latest).HasDefaultValue(0);
        t.Property(a => a.release_version).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });


      builder.Entity<WHS_DELIVERY_PORT>(t =>
      {
        var t_table_name = nameof(WHS_DELIVERY_PORT).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("delivery port");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.delivery_dock_pk });
        t.HasIndex(a => new { a.warehouse_pk });
        t.HasIndex(a => new { a.delivery_dock_pk, a.port_code }).IsUnique();

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_DELIVERY_DOCK>(t =>
      {
        var t_table_name = nameof(WHS_DELIVERY_DOCK).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("delivery dock");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.warehouse_pk });
        t.HasIndex(a => new { a.company_pk });
        t.HasIndex(a => new { a.dept_pk });
        t.HasIndex(a => new { a.branch_pk });

        t.HasIndex(a => new { a.warehouse_pk, a.dock_code }).IsUnique();

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SYS_USER_HEADER_TEMPLATE>(t =>
      {
        var t_table_name = nameof(SYS_USER_HEADER_TEMPLATE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("user table header template");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.user_pk });
        t.HasIndex(a => new { a.header_table_name });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<WHS_HOLIDAY>(t =>
      {
        var t_table_name = nameof(WHS_HOLIDAY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("whs holiday");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.is_active, a.country_code, a.holiday_date, a.warehouse_pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);


        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_DELIVERY_REMINDER_CONFIG>(t =>
      {
        var t_table_name = nameof(WHS_DELIVERY_REMINDER_CONFIG).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("whs delivery reminder config");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.is_active });
        t.HasIndex(a => new { a.is_active, a.config_code });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);


        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_DELIVERY_REMINDER_LOG>(t =>
      {
        var t_table_name = nameof(WHS_DELIVERY_REMINDER_LOG).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("whs holiday");
        });
        t.HasIndex(a => new { a.pk });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");


        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });
      builder.Entity<WHS_ORDER_SI_ITEM>(t =>
      {
        var t_table_name = nameof(WHS_ORDER_SI_ITEM).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("whs order si item");
        });
        t.HasIndex(a => new { a.pk });
        t.HasIndex(a => new { a.whs_si_parent_table, a.whs_si_parent_id });

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.whs_si_is_palletization).HasDefaultValue(0);
        t.Property(a => a.whs_si_is_battery_included).HasDefaultValue(0);


        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<AR_SETTLEMENT_GROUP>(t =>
      {
        var t_table_name = nameof(AR_SETTLEMENT_GROUP).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("AR结算组定义");
        });
        t.HasIndex(a => new { a.pk })
                  .HasDatabaseName("IX_ar_settlement_group_pk");
        t.HasIndex(a => new { a.asg_code, a.is_active, a.Id })
                  .HasDatabaseName("IX_ar_settlement_group_code_active_id");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<AR_DEBTOR_GROUP>(t =>
      {
        var t_table_name = nameof(AR_DEBTOR_GROUP).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("AR债务人组定义");
        });
        t.HasIndex(a => new { a.pk })
                  .HasDatabaseName("IX_ar_debtor_group_pk");
        t.HasIndex(a => new { a.adg_code, a.is_active, a.Id })
                  .HasDatabaseName("IX_ar_debtor_group_code_active_id");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<AR_PROFILE>(t =>
      {
        var t_table_name = nameof(AR_PROFILE).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("AR账户扩展配置");
        });
        t.HasIndex(a => new { a.pk })
                  .HasDatabaseName("IX_ar_profile_pk");
        t.HasIndex(a => new { a.org_detail })
                  .HasDatabaseName("IX_ar_profile_org_detail");
        t.HasIndex(a => new { a.org_header, a.is_active, a.Id })
                  .HasDatabaseName("IX_ar_profile_org_header_active_id");
        t.HasIndex(a => new { a.ar_settlement_group })
                  .HasDatabaseName("IX_ar_profile_settlement_group");
        t.HasIndex(a => new { a.ar_debtor_group })
                  .HasDatabaseName("IX_ar_profile_debtor_group");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<AR_AGING_SUMMARY>(t =>
      {
        var t_table_name = nameof(AR_AGING_SUMMARY).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("AR账龄汇总");
        });
        t.HasIndex(a => new { a.pk })
                  .HasDatabaseName("IX_ar_aging_summary_pk");
        t.HasIndex(a => new { a.tth_pk })
                  .HasDatabaseName("IX_ar_aging_summary_tth_pk");
        t.HasIndex(a => new { a.org_detail, a.aas_period, a.aas_aging_method })
                  .HasDatabaseName("IX_ar_aging_summary_org_period_method");
        t.HasIndex(a => new { a.aas_account_code, a.aas_invoice_currency, a.aas_period })
                  .HasDatabaseName("IX_ar_aging_summary_account_currency_period");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<SOA_RECORD>(t =>
      {
        var t_table_name = nameof(SOA_RECORD).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("对账单生成记录");
        });
        t.HasIndex(a => new { a.pk })
                  .HasDatabaseName("IX_soa_record_pk");
        t.HasIndex(a => new { a.org_detail, a.soa_currency })
                  .HasDatabaseName("IX_soa_record_org_detail_currency");
        t.HasIndex(a => new { a.soa_account, a.soa_date })
                  .HasDatabaseName("IX_soa_record_account_date");
        t.HasIndex(a => new { a.soa_status })
                  .HasDatabaseName("IX_soa_record_status");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.soa_page_count).HasDefaultValue(0);
        t.Property(a => a.soa_status).HasDefaultValue("PENDING");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<NET_AR_AP_MATCHING>(t =>
      {
        var t_table_name = nameof(NET_AR_AP_MATCHING).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("AR/AP净额抵扣匹配记录");
        });
        t.HasIndex(a => new { a.pk })
                  .HasDatabaseName("IX_net_ar_ap_matching_pk");
        t.HasIndex(a => new { a.ar_tth_pk })
                  .HasDatabaseName("IX_net_ar_ap_matching_ar_tth");
        t.HasIndex(a => new { a.ap_tth_pk })
                  .HasDatabaseName("IX_net_ar_ap_matching_ap_tth");
        t.HasIndex(a => new { a.nam_ar_account, a.nam_ap_account, a.nam_currency })
                  .HasDatabaseName("IX_net_ar_ap_matching_accounts_currency");
        t.HasIndex(a => new { a.nam_match_status })
                  .HasDatabaseName("IX_net_ar_ap_matching_status");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.nam_match_status).HasDefaultValue("UNMATCHED");

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

      builder.Entity<AR_IMPORT_LOG>(t =>
      {
        var t_table_name = nameof(AR_IMPORT_LOG).ToLower();

        t.HasKey(a => a.Id).HasName($"{t_table_name}_pk");
        t.ToTable(t_table_name, a =>
        {
          a.HasComment("AR报表上传历史记录");
        });
        t.HasIndex(a => new { a.pk })
                  .HasDatabaseName("IX_ar_import_log_pk");
        t.HasIndex(a => new { a.import_batch_no })
                  .HasDatabaseName("IX_ar_import_log_batch_no");
        t.HasIndex(a => new { a.import_year, a.import_week, a.is_active, a.Id })
                  .HasDatabaseName("IX_ar_import_log_year_week_active_id");

        t.Property(a => a.pk).HasDefaultValueSql("NEWID()");
        t.Property(a => a.import_status).HasDefaultValue("SUCCESS");
        t.Property(a => a.is_active).HasDefaultValue(1);

        t.Property(a => a.CreationTime).HasDefaultValueSql("getutcdate()").HasComment("Creation Time");
        t.Property(a => a.CreatorUserId).HasDefaultValue(null).HasComment("Creator User");
        t.Property(a => a.LastModificationTime).HasDefaultValue(null).HasComment("Last Modification Time");
        t.Property(a => a.LastModifierUserId).HasDefaultValue(null).HasComment("LastModifier User");
      });

    }
  }
}
