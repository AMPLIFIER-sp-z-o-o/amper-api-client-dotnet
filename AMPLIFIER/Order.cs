using System;
using System.Collections.Generic;
using System.Text;

namespace Amplifier
{
    public class OrderList
    {
        public string token { get; set; }
        public DateTime created { get; set; }
        public string status { get; set; }
        public string user_email { get; set; }
        public string total_gross { get; set; }
    }

    public class OrderLine
    {
        public int id { get; set; }
        public List<object> attributes { get; set; }
        public string product_external_id { get; set; }
        public string product_short_code { get; set; }
        public string external_id { get; set; }
        public string product_name { get; set; }
        public string product_sku { get; set; }
        public string product_ean { get; set; }
        public int? resale_promotion_id { get; set; }
        public decimal quantity { get; set; }
        public string base_price_net { get; set; }
        public string discount { get; set; }
        public string unit_price_net { get; set; }
        public string unit_price_gross { get; set; }
        public string tax_rate { get; set; }
        public bool is_promotion_reward { get; set; }
        public decimal? piggy_bank_budget { get; set; }
        public decimal? piggy_bank_budget_built { get; set; }
        public int product { get; set; }
        public int? promotion_condition { get; set; }
        public Promotion? promotion { get; set; }
        public bool product_is_bundle { get; set; }
        public List<BundleItem> bundle_items { get; set; }
    }

    public class ShippingAddress
    {
        public string external_id { get; set; }
        public int id { get; set; }
        public object deleted { get; set; }
        public string name { get; set; }
        public string city { get; set; }
        public string postal_code { get; set; }
        public string street { get; set; }
        public object street_continuation { get; set; }
        public string email { get; set; }
        public object phone { get; set; }
        public string voivodeship { get; set; }
        public string tax_id { get; set; }
        public string company_name { get; set; }
        public int customer { get; set; }
    }

    public class Order
    {
        public int? id { get; set; }
        public string external_id { get; set; }
        public string token { get; set; }
        public List<OrderLine> lines { get; set; }
        public string customer_external_id { get; set; }
        public ShippingAddress shipping_address { get; set; }
        public ShippingAddress billing_address { get; set; }
        public Customer customer { get; set; }
        public DateTime created { get; set; }
        public DateTime updated { get; set; }
        public DateTime? delivery_date { get; set; }
        public string status { get; set; }
        public string user_email { get; set; }
        public string shipping_price_net { get; set; }
        public string shipping_price_gross { get; set; }
        public string products_total_net { get; set; }
        public string products_total_gross { get; set; }
        public string total_net { get; set; }
        public string total_gross { get; set; }
        public decimal paid { get; set; }
        public decimal discount_amount { get; set; }
        public string customer_note { get; set; }
        public int? shipment_type { get; set; }
        public string order_number { get; set; }
        public string order_type { get; set; }
        public string form_of_payment { get; set; }
        public object order_metadata { get; set; }
        public string documentSource { get; set; }
    }

    public class RelatedOrder
    {
        public int? id { get; set; }
        public string external_id { get; set; }
        public string token { get; set; }
        public List<RelatedOrderLine> lines { get; set; }
        public string customer_external_id { get; set; }
        public int? shipping_address { get; set; }
        public int? billing_address { get; set; }
        public int? customer { get; set; }
        public DateTime created { get; set; }
        public DateTime updated { get; set; }
        public string status { get; set; }
        public string user_email { get; set; }
        public string shipping_price_net { get; set; }
        public string shipping_price_gross { get; set; }
        public string products_total_net { get; set; }
        public string products_total_gross { get; set; }
        public string total_net { get; set; }
        public string total_gross { get; set; }
        public decimal paid { get; set; }
        public decimal discount_amount { get; set; }
        public string customer_note { get; set; }
        public int? shipment_type { get; set; }
        public string order_number { get; set; }
        public string order_type { get; set; }
        public string form_of_payment { get; set; }
    }

    public class RelatedOrderLine
    {
        public int id { get; set; }
        public List<object> attributes { get; set; }
        public string product_external_id { get; set; }
        public string product_short_code { get; set; }
        public string external_id { get; set; }
        public string product_name { get; set; }
        public string product_sku { get; set; }
        public decimal quantity { get; set; }
        public string base_price_net { get; set; }
        public string discount { get; set; }
        public string unit_price_net { get; set; }
        public string unit_price_gross { get; set; }
        public string tax_rate { get; set; }
        public bool is_promotion_reward { get; set; }
        public int product { get; set; }
        public int? promotion_condition { get; set; }
    }

    public class ExternalOrder
    {
        public string customer_external_id { get; set; }
        public bool is_producer_order { get; set; }
        public string producer_order_number { get; set; }
        public string document_provider_short_name { get; set; }
        public string description { get; set; }
        public List<ExternalOrderLine> lines { get; set; }
        public string shipment_type_id { get; set; }
        public string recipient_order_number { get; set; }
    }

    public class ExternalOrderLine
    {
        public decimal quantity { get; set; }
        public string product_external_id { get; set; }
        public string ean { get; set; }
        public decimal? suggested_price { get; set; }
    }
}