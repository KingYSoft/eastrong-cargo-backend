using System.Collections.Generic;

namespace SjcEBooking.Application.Pdf.Dto
{
    /// <summary>
    /// Arrival Notice PDF 模板渲染模型。
    /// </summary>
    public class ArrivalNoticePdfTemplateDto
    {
        // === 公司头部（静态区）===

        /// <summary>Logo DataUri (base64)。</summary>
        public string LogoDataUri { get; set; }

        /// <summary>公司名称。</summary>
        public string CompanyName { get; set; }

        /// <summary>公司地址（多行，已格式化）。</summary>
        public string CompanyAddress { get; set; }
        public string CompanyAddress1 { get; set; }
        public string CompanyAddress2 { get; set; }

        /// <summary>公司电话。</summary>
        public string CompanyTel { get; set; }

        // === 收件方地址块（左上）===

        /// <summary>收件方标题（固定 "THE IMPORT MANAGER"）。</summary>
        public string ConsigneeHeader { get; set; }

        /// <summary>收件方公司名称。</summary>
        public string ConsigneeCompanyName { get; set; }

        /// <summary>收件方地址（多行，已格式化）。</summary>
        public string ConsigneeAddress { get; set; }

        // === 右侧元信息栏 ===

        /// <summary>货运编号（SHP_SHIPMENT.shp_consign_no）。</summary>
        public string ShipmentNo { get; set; }

        /// <summary>Consol 编号（CON_CONSOL.con_unique_consign_ref）。</summary>
        public string ConsolNo { get; set; }

        /// <summary>打印日期（格式 "dd-MMM-yy HH:mm"）。</summary>
        public string PrintedDate { get; set; }

        /// <summary>可提货日期（CTR_CONTAINER.ctr_fcl_available，取第一条货柜）。</summary>
        public string AvailableDate { get; set; }

        // === 货主信息 ===

        /// <summary>发货方描述（SHIPPER 公司名 + 地址多行拼接）。</summary>
        public string ConsignorDesc { get; set; }

        /// <summary>收货方描述（CONSIGNEE 公司名 + 地址多行拼接）。</summary>
        public string ConsigneeDesc { get; set; }

        /// <summary>打印人（EBOOKING_SYS_USER.full_name 或 session.user_full_name）。</summary>
        public string PrintedBy { get; set; }

        // === 单据号 ===

        /// <summary>订单号（SHP_SHIPMENT.shp_po_number）。</summary>
        public string OrderNumbers { get; set; }

        /// <summary>海运主提单号（CON_CONSOL.con_master_bill_num）。</summary>
        public string OceanBillOfLading { get; set; }

        /// <summary>分提单号（SHP_SHIPMENT.shp_house_bill）。</summary>
        public string HouseBillOfLading { get; set; }

        // === 运输路线与时间 ===

        /// <summary>船名/航次（"con_vessel / con_voyage"）。</summary>
        public string VesselVoyage { get; set; }

        /// <summary>目的港（shp_destination + shp_destination_name）。</summary>
        public string Destination { get; set; }

        /// <summary>预计到港日期（SHP_SHIPMENT.shp_eta）。</summary>
        public string Eta { get; set; }

        /// <summary>收货地（shp_origin + shp_origin_name）。</summary>
        public string GoodsCollectedFrom { get; set; }

        /// <summary>预计离港日期（SHP_SHIPMENT.shp_etd）。</summary>
        public string Etd { get; set; }

        /// <summary>交货地（shp_place_of_delivery + shp_place_of_delivery_name）。</summary>
        public string GoodsDeliveredTo { get; set; }

        /// <summary>交货预计到达日期（SHP_SHIPMENT.shp_eta，独立属性便于模板控制）。</summary>
        public string EtaDelivery { get; set; }

        // === 货物属性 ===

        /// <summary>放货类型（SHP_SHIPMENT.shp_release_type）。</summary>
        public string ReleaseType { get; set; }

        /// <summary>货物种类（SHP_SHIPMENT.shp_commodity）。</summary>
        public string CommodityType { get; set; }

        // === 货柜信息行集合 ===

        /// <summary>货柜明细行列表。</summary>
        public List<ArrivalNoticeContainerRow> ContainerRows { get; set; } = new List<ArrivalNoticeContainerRow>();

        // === 包装摘要行 ===

        /// <summary>包装件数摘要（如 "N PLT (Outer), N CTN (Inner)"）。</summary>
        public string Packages { get; set; }

        /// <summary>实际重量（shp_actual_weight + shp_unit_of_weight）。</summary>
        public string PackageWeight { get; set; }

        /// <summary>实际体积（shp_actual_volume + shp_unit_of_volume）。</summary>
        public string PackageVolume { get; set; }

        /// <summary>计费重量/体积（shp_actual_chargeable + shp_unit_of_volume）。</summary>
        public string Chargeable { get; set; }

        /// <summary>预计交货日期（SHP_SHIPMENT.shp_est_delivery）。</summary>
        public string EstDelivery { get; set; }

        // === 货物描述 ===

        /// <summary>货物描述（SHP_SHIPMENT.shp_goods_description）。</summary>
        public string GoodsDescription { get; set; }

        /// <summary>唛头（SHP_SHIPMENT.shp_marks_nos）。</summary>
        public string MarksAndNumbers { get; set; }
    }

    /// <summary>
    /// Arrival Notice 货柜明细行。
    /// </summary>
    public class ArrivalNoticeContainerRow
    {
        /// <summary>货柜号（CTR_CONTAINER.ctr_container_num）。</summary>
        public string ContainerNo { get; set; }

        /// <summary>铅封号（CTR_CONTAINER.ctr_seal_num）。</summary>
        public string SealNo { get; set; }

        /// <summary>货柜类型（CTR_CONTAINER.ctr_type）。</summary>
        public string ContainerType { get; set; }

        /// <summary>重量（ctr_gross_weight + ctr_gross_weight_uom 格式化，如 "2031.000 KG"）。</summary>
        public string Weight { get; set; }

        /// <summary>体积（ctr_volume + ctr_volume_uom 格式化，如 "10.290 M3"）。</summary>
        public string Volume { get; set; }

        /// <summary>件数（ctr_pack_count + ctr_pack_type 格式化，如 "5 PLT"）。</summary>
        public string Packs { get; set; }
    }
}
