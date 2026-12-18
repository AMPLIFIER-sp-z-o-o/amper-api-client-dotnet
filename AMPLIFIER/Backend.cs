using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Amplifier.Utils;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Amplifier
{
    public class Backend : IDisposable
    {
        private readonly HttpClient _client = new HttpClient();
        private readonly WSConfig _wsConfig = null;

        public Backend(WSConfig wsConfig)
        {
            this._wsConfig = wsConfig;
            _client.DefaultRequestHeaders.Accept.Clear();
            AttachAuthorizationHeader();
        }

        private void AttachAuthorizationHeader()
        {
            _client.DefaultRequestHeaders.Remove("Authorization");
            _client.DefaultRequestHeaders.Add("Authorization", "Bearer " + _wsConfig.JWTToken["access_token"]);
        }

        public async System.Threading.Tasks.Task SendProductsAsync(List<Product> products)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + products.Count() + " products records.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "products-import",
                    new StringContent(JsonConvert.SerializeObject(products), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error, 
                        "FAILURE while sending products after " + watch.ElapsedMilliseconds + " ms; " 
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info, 
                        "Success while sending products records after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendPriceLevelsAsync(List<PriceLevel> priceLevels, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + priceLevels.Count() + " price levels.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "price-levels-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(priceLevels), Encoding.UTF8, "application/json"));

                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending price levels after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending price levels after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendPricesAsync(List<Price> priceLevels, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                string content = JsonConvert.SerializeObject(priceLevels);
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + priceLevels.Count() + " prices. Size: " + content.Length);
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "prices-import" + incrementalQuery,
                    new StringContent(content, Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending prices after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending prices after " + watch.ElapsedMilliseconds + " ms. Status: " + ((int)response.StatusCode).ToString());
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendStockLocationsAsync(List<StockLocation> stockLocations)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + stockLocations.Count() + " stock locations.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "stock-locations-import",
                    new StringContent(JsonConvert.SerializeObject(stockLocations), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending stock locations after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending stock locations after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendStocksAsync(List<Stock> stocks)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + stocks.Count() + " stocks.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "stocks-import",
                    new StringContent(JsonConvert.SerializeObject(stocks), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending stocks after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending stocks after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendProductCategoriesAsync(List<ProductCategory> categories)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + categories.Count() + " product categories.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "product-categories-import",
                    new StringContent(JsonConvert.SerializeObject(categories), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending product categories after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending product categories after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendProductCategoriesRelationAsyncsAsync(
            List<ProductCategoryRelation> relations)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + relations.Count() + " product categories relations.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "product-categories-relation-import",
                    new StringContent(JsonConvert.SerializeObject(relations), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending product categories relations after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending product categories relations after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendCustomerProductsRelationAsyncsAsync(
            List<CustomerProductRelation> relations, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + relations.Count() + " customer products relations.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "customer-products-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(relations), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending customer products relations after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending customer products relations after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendCustomerProductLogisticMinimumAsync(
            List<CustomerProductLogisticMinimum> relations, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + relations.Count() + " customer product logistics.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = new HttpResponseMessage();
                if (relations.Count < 1000000)
                {
                    response = await _client.PostAsync(_wsConfig.B2BWSUrl + "customer-logistic-minimum-import" + incrementalQuery,
                        new StringContent(JsonConvert.SerializeObject(relations), Encoding.UTF8, "application/json"));
                }
                else
                {
                    StringBuilder sb = new StringBuilder();
                    StringWriter sw = new StringWriter(sb);

                    using (JsonWriter writer = new JsonTextWriter(sw))
                    {
                        var serializer = new JsonSerializer();
                        serializer.Serialize(writer, relations);

                        response = await _client.PostAsync(_wsConfig.B2BWSUrl + "customer-logistic-minimum-import" + incrementalQuery,
                             new StringContent(sw.ToString(), Encoding.UTF8, "application/json"));
                    }
                }
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending customer product logistics after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending customer product logistics after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendRelatedProductsAsync(List<RelatedProducts> related_products)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + related_products.Count() + " related products.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "product-related-products-import",
                    new StringContent(JsonConvert.SerializeObject(related_products), Encoding.UTF8,
                        "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending related products after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending related products after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendProductSetsAsync(List<ProductSets> product_sets)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + product_sets.Count() + " product sets.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "product-sets-import",
                    new StringContent(JsonConvert.SerializeObject(product_sets), Encoding.UTF8,
                        "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending product sets after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending product sets after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendAccountsAsync(List<Account> accounts, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + accounts.Count() + " accounts.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "accounts-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(accounts), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending accounts after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending accounts after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task<HttpResponseMessage> SendDocumentsAsync(List<Document> documents)
        {
            HttpResponseMessage? response = null;
            try
            {
                await ValidateJWTToken();
                IEnumerable<List<Document>> toSend = WSUtilities.SplitList(documents);
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + documents.Count() + " documents.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                int errors = 0;
                foreach (List<Document> p in toSend)
                {
                    response = await _client.PostAsync(_wsConfig.B2BWSUrl + "document-import",
                        new StringContent(JsonConvert.SerializeObject(p), Encoding.UTF8, "application/json"));
                    if (!response.IsSuccessStatusCode)
                    {
                        await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending a batch of " + p.Count() + " documents; "
                        + await response.Content.ReadAsStringAsync());
                        errors++;
                    }
                }
                watch.Stop();
                await CreateLogEntryAsync(LogSeverity.Info,
                    "Sending documents finished after " + watch.ElapsedMilliseconds + " ms with " + errors + " errors.");
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
            return response;
        }

        public async System.Threading.Tasks.Task SendAlignDocumentAsync(Document document)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send align document.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "document-align",
                    new StringContent(JsonConvert.SerializeObject(document), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending align document after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending align document after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendSettlementsAsync(List<Settlement> settlements, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + settlements.Count() + " settlements.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "settlement-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(settlements), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending settlements after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending settlements after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendCategoryDiscountAsync(List<CategoryDiscount> category_discounts, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + category_discounts.Count() + " category discounts.");
                List<List<CategoryDiscount>> toSend = WSUtilities.SplitList(category_discounts, 50000).ToList();
                string first_package = "1";
                string last_package = "0";
                string single_thread = "1";
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "&incremental=1" : "";
                string importProcessQuery = "";
                for (int i = 0; i < toSend.Count; i++)
                {
                    List<CategoryDiscount> p = toSend[i];
                    if (i == toSend.Count - 1)
                    {
                        last_package = "1";
                        single_thread = "0";
                    }

                    var response = await _client.PostAsync(
                        _wsConfig.B2BWSUrl + "category-discount-import?single_thread=1&first_package=" + first_package +
                        "&last_package=" + last_package + "&single_thread=" + single_thread + incrementalQuery + importProcessQuery,
                        new StringContent(JsonConvert.SerializeObject(p), Encoding.UTF8, "application/json"));
                    if (first_package == "1")
                    {
                        if (!response.IsSuccessStatusCode)
                        {
                            await CreateLogEntryAsync(LogSeverity.Error, "FAILURE while starting category discount import: " 
                                + await response.Content.ReadAsStringAsync());
                            return;
                        }
                        string importProcessId = GetImportProcessId(await response.Content.ReadAsStringAsync());
                        if (importProcessId != null)
                            importProcessQuery = "&import_process_id=" + Uri.EscapeDataString(importProcessId);
                    }
                    first_package = "0";
                    if (!response.IsSuccessStatusCode)
                    {
                        await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending a batch of " + p.Count() + " category discounts, aborting; "
                        + await response.Content.ReadAsStringAsync());
                        return;
                    }
                }
                watch.Stop();
                await CreateLogEntryAsync(LogSeverity.Info,
                    "Sending category discounts finished after " + watch.ElapsedMilliseconds + " ms.");
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task<string> SendFile(string path, string fileName, string product_external_id,
            string order)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send file " + fileName);
                var fileBytes = File.ReadAllBytes(path);
                var byteArrayContent = new ByteArrayContent(fileBytes);
                var multipartContent = new MultipartFormDataContent();
                multipartContent.Add(byteArrayContent, "image", fileName);
                multipartContent.Add(new StringContent(order), "order");
                multipartContent.Add(new StringContent("0"), "product_id");
                multipartContent.Add(new StringContent(fileName), "alt");
                multipartContent.Add(new StringContent(product_external_id), "product_external_id");
                var watch = System.Diagnostics.Stopwatch.StartNew();

                var response = await _client.PostAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "product-images/",
                    multipartContent);
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending file after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                    return await response.Content.ReadAsStringAsync();
                }

                var stringData = await response.Content.ReadAsStringAsync();
                ProductImage imageObj = JsonConvert.DeserializeObject<ProductImage>(stringData)!;
                watch.Stop();
                await CreateLogEntryAsync(LogSeverity.Info,
                    "Success while sending file after " + watch.ElapsedMilliseconds + " ms.");
                if(imageObj.product_id > 0)
                    return "OK";
                return "Image was not assigned to product.";
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return e.Message;
            }
        }

        public async System.Threading.Tasks.Task<List<Order>> GetListOfOrders(string status)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get list of orders for status " + status);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response =
                    await _client.GetAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "orders-translator/?status=" +
                                           status);
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting list of orders after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting list of orders after " + watch.ElapsedMilliseconds + " ms.");
                }
                List<Order> orders = JsonConvert.DeserializeObject<List<Order>>(await response.Content.ReadAsStringAsync());
                return orders;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return new List<Order>();
            }
        }

        public async System.Threading.Tasks.Task<Order> GetOrder(string token)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get order for token " + token);
                string uri = String.Format(_wsConfig.B2BWSUrl.Replace("api/", "") + "orders-translator/{0}/", token);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response = await _client.GetAsync(uri);
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting order after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting order after " + watch.ElapsedMilliseconds + " ms.");
                }
                Order order = JsonConvert.DeserializeObject<Order>(await response.Content.ReadAsStringAsync());
                return order;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return null;
            }
        }

        public async System.Threading.Tasks.Task<string> ChangeOrderStatus(string status, string token)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to change order status for token " + token);
                var content = JsonConvert.SerializeObject(new {status = status});
                string uri = String.Format(_wsConfig.B2BWSUrl.Replace("api/", "") + "orders-translator/{0}/", token);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.SendAsync(new HttpRequestMessage(new HttpMethod("PATCH"), uri)
                {
                    Content = new StringContent(content, Encoding.UTF8, "application/json")
                });
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while changing order status after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while changing order status after " + watch.ElapsedMilliseconds + " ms.");
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return string.Empty;
            }
        }

        public async System.Threading.Tasks.Task<List<RelatedOrder>> GetRelatedOrders(string document_id)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get list of orders related to document " + document_id);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string uri = String.Format(_wsConfig.B2BWSUrl.Replace("api/", "") + "documents/{0}/related-orders/", document_id);
                HttpResponseMessage response = await _client.GetAsync(uri);
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting list of orders after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting list of orders after " + watch.ElapsedMilliseconds + " ms.");
                }
                List<RelatedOrder> orders = JsonConvert.DeserializeObject<List<RelatedOrder>>(await response.Content.ReadAsStringAsync());
                return orders;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return new List<RelatedOrder>();
            }
        }

        public async System.Threading.Tasks.Task SendAddresses(List<Address> addresses, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + addresses.Count() + " addresses.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "addresses-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(addresses), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending addresses after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending addresses after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task<List<Complaint>> GetListOfComplaints(string status = "NEW")
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get list of complaints.");
                string uri = String.Format(_wsConfig.B2BWSUrl.Replace("api/", "") + "complaints-translator/?status={0}", status);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response = await _client.GetAsync(uri);
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting list of complaints after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting list of complaints after " + watch.ElapsedMilliseconds + " ms.");
                }
                List<Complaint> complaintList = JsonConvert.DeserializeObject<List<Complaint>>( await response.Content.ReadAsStringAsync());
                return complaintList;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return new List<Complaint>();
            }
        }
        
        public async System.Threading.Tasks.Task<string> ChangeComplaintStatus(string status, string token)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to change complaint status for token " + token);
                var content = JsonConvert.SerializeObject(new { status = status });
                string uri = String.Format(_wsConfig.B2BWSUrl.Replace("api/", "") + "complaints-translator/{0}/", token);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.SendAsync(new HttpRequestMessage(new HttpMethod("PATCH"), uri)
                {
                    Content = new StringContent(content, Encoding.UTF8, "application/json")
                });
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while changing complaint status after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while changing complaint status after " + watch.ElapsedMilliseconds + " ms.");
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return string.Empty;
            }

        }

        public async System.Threading.Tasks.Task SendCustomerCategoriesAsync(List<CustomerCategory> categories, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + categories.Count() + " categories.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "customer-categories-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(categories), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending categories after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending categories after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendCustomerCategoriesRelationAsyncsAsync(
            List<CustomerCategoryRelation> relations, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + relations.Count() + " customer categories relations.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "customer-categories-relation-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(relations), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending customer categories relations after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending customer categories relations after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendPriceLevelAssigmentAsync(List<PriceLevelAssigment> assigments, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + assigments.Count() + " price level assignments.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "price-level-assigment-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(assigments), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending price level assignments after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending price level assignments after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendPromotionsAsync(List<Promotion> promotions)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + promotions.Count() + " promotions.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "promotions-import",
                    new StringContent(JsonConvert.SerializeObject(promotions), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending promotions after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending promotions after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendPromotinCustomersAsync(List<PromotionCustomer> promotions)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + promotions.Count() + " promotion customers.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "promotions-customers-import",
                    new StringContent(JsonConvert.SerializeObject(promotions), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending promotion customers after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending promotion customers after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendPromotionCustomerCategoriesAsync(List<PromotionCustomerCategory> promotions)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + promotions.Count() + " promotion customer categories.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "promotions-customer-categories-import",
                    new StringContent(JsonConvert.SerializeObject(promotions), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending promotion customer categories after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending promotion customer categories after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }        
        
        public async System.Threading.Tasks.Task<List<Document>> GetListOfDocuments(string status)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get list of documents.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response =
                    await _client.GetAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "documents-translator/?status=" +
                                           status);
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting list of documents after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting list of documents after " + watch.ElapsedMilliseconds + " ms.");
                }

                List<Document> documents = JsonConvert.DeserializeObject<List<Document>>(await response.Content.ReadAsStringAsync());
                return documents;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return new List<Document>();
            }
        }

        /// <summary>
        /// Reads orders from orders-translator as a stream and passes them to <paramref name="processBatch"/>
        /// in batches of <paramref name="batchSize"/>, without loading the whole response into memory.
        /// Throws when WS fails or the list is incomplete; batches processed before the failure stay processed.
        /// Time spent in <paramref name="processBatch"/> does not count against the HTTP timeout.
        /// </summary>
        /// <param name="status">Value of the status filter, e.g. "Pending,Awaiting_Fulfilment". Empty means no filter.</param>
        /// <param name="filters">Additional query parameters, e.g. { "amp_import", "1" }.</param>
        /// <returns>The number of orders passed to <paramref name="processBatch"/>.</returns>
        public System.Threading.Tasks.Task<int> StreamOrdersAsync(string status, Func<List<Order>, System.Threading.Tasks.Task> processBatch,
            int batchSize = 100, IDictionary<string, string>? filters = null)
        {
            return StreamListAsync("orders", "orders-translator/", status, filters, processBatch, batchSize);
        }

        /// <summary>
        /// Reads documents from documents-translator as a stream and passes them to <paramref name="processBatch"/>
        /// in batches of <paramref name="batchSize"/>, without loading the whole response into memory.
        /// Throws when WS fails or the list is incomplete; batches processed before the failure stay processed.
        /// Time spent in <paramref name="processBatch"/> does not count against the HTTP timeout.
        /// </summary>
        /// <param name="status">Value of the status filter, e.g. "APPROVED". Empty means no filter.</param>
        /// <param name="filters">Additional query parameters.</param>
        /// <returns>The number of documents passed to <paramref name="processBatch"/>.</returns>
        public System.Threading.Tasks.Task<int> StreamDocumentsAsync(string status, Func<List<Document>, System.Threading.Tasks.Task> processBatch,
            int batchSize = 100, IDictionary<string, string>? filters = null)
        {
            return StreamListAsync("documents", "documents-translator/", status, filters, processBatch, batchSize);
        }

        private async System.Threading.Tasks.Task<int> StreamListAsync<T>(string kind, string resource, string status,
            IDictionary<string, string>? filters, Func<List<T>, System.Threading.Tasks.Task> processBatch, int batchSize)
        {
            if (processBatch == null)
                throw new ArgumentNullException(nameof(processBatch));
            if (batchSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(batchSize));

            var query = new List<string>();
            if (!string.IsNullOrEmpty(status))
                query.Add("status=" + Uri.EscapeDataString(status));
            if (filters != null)
                query.AddRange(filters.Select(f => Uri.EscapeDataString(f.Key) + "=" + Uri.EscapeDataString(f.Value ?? "")));
            string uri = _wsConfig.B2BWSUrl.Replace("api/", "") + resource + (query.Count > 0 ? "?" + string.Join("&", query) : "");

            int total = 0;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, $"About to stream list of {kind} for {uri}");

                TimeSpan budget = _client.Timeout;
                bool limited = budget != System.Threading.Timeout.InfiniteTimeSpan;
                var download = System.Diagnostics.Stopwatch.StartNew();
                var batch = new List<T>(batchSize);
                using (var limit = new System.Threading.CancellationTokenSource())
                {
                    if (limited)
                        limit.CancelAfter(budget);
                    try
                    {
                        using (var response = await _client.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead, limit.Token))
                        using (limit.Token.Register(response.Dispose))
                        {
                            if (!response.IsSuccessStatusCode)
                                throw new HttpRequestException($"HTTP {(int)response.StatusCode} while getting list of {kind}; " +
                                    await response.Content.ReadAsStringAsync());

                            using (var stream = await response.Content.ReadAsStreamAsync())
                            using (var text = new StreamReader(stream, Encoding.UTF8))
                            using (var reader = new JsonTextReader(text)
                                   {
                                       // Same values as deserializing straight into the model: dates and decimals
                                       // are converted by the model's property types, not guessed by the reader.
                                       DateParseHandling = DateParseHandling.None,
                                       FloatParseHandling = FloatParseHandling.Decimal
                                   })
                            {
                                var serializer = JsonSerializer.CreateDefault();
                                if (!await reader.ReadAsync(limit.Token) || reader.TokenType != JsonToken.StartArray)
                                    throw new JsonSerializationException($"WS did not return a list of {kind}.");
                                while (await reader.ReadAsync(limit.Token) && reader.TokenType != JsonToken.EndArray)
                                {
                                    JToken element = await JToken.ReadFromAsync(reader, limit.Token);
                                    if (element.Type == JTokenType.Null)
                                        continue;
                                    if (element.Type != JTokenType.Object)
                                        throw new JsonSerializationException($"Invalid item on the list of {kind}.");
                                    batch.Add(element.ToObject<T>(serializer)!);
                                    if (batch.Count < batchSize)
                                        continue;

                                    download.Stop();
                                    if (limited)
                                        limit.CancelAfter(System.Threading.Timeout.InfiniteTimeSpan);
                                    limit.Token.ThrowIfCancellationRequested();
                                    await processBatch(batch);
                                    total += batch.Count;
                                    batch = new List<T>(batchSize);
                                    if (limited)
                                    {
                                        TimeSpan left = budget - download.Elapsed;
                                        if (left <= TimeSpan.Zero)
                                            throw new TimeoutException($"Timed out while getting list of {kind}.");
                                        limit.CancelAfter(left);
                                    }
                                    download.Start();
                                }
                                if (reader.TokenType != JsonToken.EndArray)
                                    throw new JsonSerializationException($"Incomplete list of {kind} from WS.");
                                if (await reader.ReadAsync(limit.Token))
                                    throw new JsonSerializationException($"Unexpected content after the list of {kind}.");
                            }
                        }
                    }
                    catch (Exception e) when (limit.IsCancellationRequested && !(e is TimeoutException))
                    {
                        throw new TimeoutException($"Timed out while getting list of {kind}.", e);
                    }
                }

                if (batch.Count > 0)
                {
                    await processBatch(batch);
                    total += batch.Count;
                }
                watch.Stop();
                await CreateLogEntryAsync(LogSeverity.Info,
                    $"Success while streaming list of {kind} after {watch.ElapsedMilliseconds} ms; {total} processed.");
                return total;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error,
                    $"FAILURE while streaming list of {kind} after {watch.ElapsedMilliseconds} ms; {total} processed. {e.Message}", e);
                throw;
            }
        }

        public async System.Threading.Tasks.Task<Document> GetDocument(string id)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get a document.");
                string uri = String.Format(_wsConfig.B2BWSUrl.Replace("api/", "") + "documents-translator/{0}/", id);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response = await _client.GetAsync(uri);
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting a document after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting a document after " + watch.ElapsedMilliseconds + " ms.");
                }
                Document document = JsonConvert.DeserializeObject<Document>(await response.Content.ReadAsStringAsync());
                return document;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return null;
            }
        }

        public async System.Threading.Tasks.Task<string> ChangeDocumentStatus(string status, string id)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to change document status for id " + id);
                var content = JsonConvert.SerializeObject(new {status = status});
                string uri = String.Format(_wsConfig.B2BWSUrl.Replace("api/", "") + "documents-translator/{0}/", id);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.SendAsync(new HttpRequestMessage(new HttpMethod("PATCH"), uri)
                {
                    Content = new StringContent(content, Encoding.UTF8, "application/json")
                });

                var responseContent = await response.Content.ReadAsStringAsync();
                watch.Stop();
                if (!response.IsSuccessStatusCode)
                    await CreateLogEntryAsync(LogSeverity.Error, "FAILURE while changing document status after " + watch.ElapsedMilliseconds + " ms; " + responseContent);
                else
                    await CreateLogEntryAsync(LogSeverity.Info, "Success while changing document status after " + watch.ElapsedMilliseconds + " ms.");

                return responseContent;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return e.Message;
            }
        }

        /// <summary>
        /// Changes the status of an order and returns true only when WS confirms the change:
        /// HTTP 204, or a successful response with the same token and status. Never throws.
        /// </summary>
        public System.Threading.Tasks.Task<bool> TryChangeOrderStatus(string status, string token)
        {
            return TryChangeStatusAsync("order", "orders-translator/", status, token, result =>
            {
                string? confirmed = (string?)result["token"];
                return Guid.TryParse(confirmed, out Guid confirmedGuid) && Guid.TryParse(token, out Guid tokenGuid)
                    ? confirmedGuid == tokenGuid
                    : string.Equals(confirmed, token, StringComparison.Ordinal);
            });
        }

        /// <summary>
        /// Changes the status of a document and returns true only when WS confirms the change:
        /// HTTP 204, or a successful response with the same id and status. Never throws.
        /// </summary>
        public System.Threading.Tasks.Task<bool> TryChangeDocumentStatus(string status, string id)
        {
            // Only an integer or text id counts: 12.4 or 12.0 must not be rounded into a match for 12.
            return TryChangeStatusAsync("document", "documents-translator/", status, id, result =>
                result["id"] is JValue confirmed &&
                (confirmed.Type == JTokenType.Integer || confirmed.Type == JTokenType.String) &&
                string.Equals(Convert.ToString(confirmed.Value, System.Globalization.CultureInfo.InvariantCulture), id, StringComparison.Ordinal));
        }

        private async System.Threading.Tasks.Task<bool> TryChangeStatusAsync(string kind, string resource, string status,
            string id, Func<JObject, bool> sameObject)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(status) || string.IsNullOrWhiteSpace(id))
                    throw new ArgumentException($"Missing status or identifier when changing {kind} status.");
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, $"About to change {kind} status to {status} for {id}");
                string uri = _wsConfig.B2BWSUrl.Replace("api/", "") + resource + Uri.EscapeDataString(id) + "/";
                var watch = System.Diagnostics.Stopwatch.StartNew();
                using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), uri)
                {
                    Content = new StringContent(JsonConvert.SerializeObject(new { status }), Encoding.UTF8, "application/json")
                })
                using (var response = await _client.SendAsync(request))
                {
                    string content = response.Content == null ? "" : await response.Content.ReadAsStringAsync();
                    watch.Stop();
                    if (!response.IsSuccessStatusCode)
                    {
                        await CreateLogEntryAsync(LogSeverity.Error, $"FAILURE while changing {kind} status for {id} after " +
                            $"{watch.ElapsedMilliseconds} ms; HTTP {(int)response.StatusCode}; {content}");
                        return false;
                    }
                    if (response.StatusCode != System.Net.HttpStatusCode.NoContent)
                    {
                        JObject result = JObject.Parse(content);
                        if (!sameObject(result) || !string.Equals((string?)result["status"], status, StringComparison.OrdinalIgnoreCase))
                        {
                            await CreateLogEntryAsync(LogSeverity.Error, $"WS did not confirm {kind} status {status} for {id}; {content}");
                            return false;
                        }
                    }
                    await CreateLogEntryAsync(LogSeverity.Info, $"Success while changing {kind} status for {id} after " +
                        $"{watch.ElapsedMilliseconds} ms.");
                    return true;
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return false;
            }
        }

        /// <summary>
        /// Reports to WS that an imported order was saved in the ERP under <paramref name="erpNumber"/>
        /// (POST orders-translator/{token}/import-result/ with attempt and zk_number).
        /// Returns true only for HTTP 204. Never throws.
        /// </summary>
        /// <param name="attempt">The attempt number WS sent in the order's order_metadata.</param>
        public System.Threading.Tasks.Task<bool> TryReportImportResult(string token, int attempt, string erpNumber)
        {
            return TryPostImportResultAsync(token, attempt, "zk_number", erpNumber);
        }

        /// <summary>
        /// Reports to WS that an imported order could not be saved in the ERP
        /// (POST orders-translator/{token}/import-result/ with attempt and error_code).
        /// <paramref name="errorCode"/> must be one of "payment", "price", "confirmation" or "subiekt";
        /// WS rejects any other value with HTTP 400, and this method then returns false.
        /// Returns true only for HTTP 204. Never throws.
        /// </summary>
        /// <param name="attempt">The attempt number WS sent in the order's order_metadata.</param>
        public System.Threading.Tasks.Task<bool> TryReportImportError(string token, int attempt, string errorCode)
        {
            return TryPostImportResultAsync(token, attempt, "error_code", errorCode);
        }

        private async System.Threading.Tasks.Task<bool> TryPostImportResultAsync(string token, int attempt, string field, string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(token) || attempt <= 0 || string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException($"Missing token, attempt or {field} when reporting import result.");
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, $"About to report import result for {token}, attempt {attempt}: {field} {value}");
                string uri = _wsConfig.B2BWSUrl.Replace("api/", "") + "orders-translator/" + Uri.EscapeDataString(token) + "/import-result/";
                var body = new JObject { ["attempt"] = attempt, [field] = value };
                var watch = System.Diagnostics.Stopwatch.StartNew();
                using (var request = new HttpRequestMessage(HttpMethod.Post, uri)
                {
                    Content = new StringContent(body.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, "application/json")
                })
                // Only the status matters: the body of an error response is not downloaded.
                using (var response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead))
                {
                    watch.Stop();
                    if (response.StatusCode != System.Net.HttpStatusCode.NoContent)
                    {
                        await CreateLogEntryAsync(LogSeverity.Error, $"WS did not confirm import result for {token}, attempt {attempt} " +
                            $"after {watch.ElapsedMilliseconds} ms; HTTP {(int)response.StatusCode}");
                        return false;
                    }
                    await CreateLogEntryAsync(LogSeverity.Info, $"Success while reporting import result for {token}, attempt {attempt} " +
                        $"after {watch.ElapsedMilliseconds} ms.");
                    return true;
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return false;
            }
        }

        public async System.Threading.Tasks.Task SendUnitOfMeasuresAsync(List<UnitOfMeasure> units)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + units.Count() + " units of measure.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "unitofmeasure-import",
                    new StringContent(JsonConvert.SerializeObject(units), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending units of measure after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending units of measure after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        public event EventHandler OnBackendLogEntry;

        public async System.Threading.Tasks.Task CreateLogEntryAsync(string level, string message)
        {
            try
            {
                await ValidateJWTToken();
                OnBackendLogEntry?.Invoke(this, new BackendLogEntryEventArgs<BackendLog>(new BackendLog(level, message)));
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public async System.Threading.Tasks.Task CreateLogEntryAsync(string level, string message, Exception ex)
        {
            try
            {
                await ValidateJWTToken();
                OnBackendLogEntry?.Invoke(this, new BackendLogEntryEventArgs<BackendLog>(new BackendLog(level, message, ex)));
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public async System.Threading.Tasks.Task SendDefaultPriceOverwriteForCategoryDiscountAsync(List<DefaultPriceOverwriteForCategoryDiscount> overwrites, bool isIncremental = false)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + overwrites.Count() + " default price overwrites for category discounts.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                string incrementalQuery = isIncremental ? "?incremental=1" : "";
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "default-price-overwrite-import" + incrementalQuery,
                    new StringContent(JsonConvert.SerializeObject(overwrites), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending default price overwrites for category discounts after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending default price overwrites for category discounts after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async Task ValidateJWTToken()
        {
            if (!WSUtilities.IsTokenExpired((string) _wsConfig.JWTToken["access_token"]))
                await RefreshToken();
            else if (_client.DefaultRequestHeaders.Authorization?.Parameter != (string)_wsConfig.JWTToken["access_token"])
                AttachAuthorizationHeader();
        }

        private async Task RefreshToken()
        {
            var response = await _client.PostAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "auth/token-refresh/",
                new StringContent(JsonConvert.SerializeObject(_wsConfig.JWTToken), Encoding.UTF8, "application/json"));
            if (!response.IsSuccessStatusCode)
                await CreateLogEntryAsync(LogSeverity.Error, "JWT token refresh failed; " + await response.Content.ReadAsStringAsync());
            else
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                _wsConfig.JWTToken = JObject.Parse(responseContent);
                AttachAuthorizationHeader();
                await CreateLogEntryAsync(LogSeverity.Info, "JWT token refresh successful.");
            }
        }

        private static string GetImportProcessId(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return null;
            try
            {
                JToken id = JObject.Parse(content)["import_process_id"];
                return id == null || id.Type == JTokenType.Null ? null : id.ToString();
            }
            catch (JsonReaderException)
            {
                return null;
            }
        }

        public async System.Threading.Tasks.Task SendPaymentFormsAsync(List<PaymentForm> payment_forms)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + payment_forms.Count() + " payment forms.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "payment-forms-import",
                    new StringContent(JsonConvert.SerializeObject(payment_forms), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending payment forms after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending payment forms after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendCustomerSalesRepresentativeRelationAsync(List<CustomerSalesRepresentative> sf_customer_relations)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + sf_customer_relations.Count() + " customer sales rep relations.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "customer-sales-representative-import",
                    new StringContent(JsonConvert.SerializeObject(sf_customer_relations), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending customer sales rep relations after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending customer sales rep relations after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendSchedulesAsync(List<SchedulerEntry> schedules)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + schedules.Count() + " schedules.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "schedules-import",
                    new StringContent(JsonConvert.SerializeObject(schedules), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending schedules after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending schedules after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendCustomerTasksAsync(List<CustomerTask> schedules)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + schedules.Count() + " customer tasks.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "customer-tasks-import",
                    new StringContent(JsonConvert.SerializeObject(schedules), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending customer tasks after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending customer tasks after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendTargetsAsync(List<Target> targets)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + targets.Count() + " targets.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "targets-import",
                    new StringContent(JsonConvert.SerializeObject(targets), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending targets after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending targets after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendManufacturersAsync(List<Manufacturer> manufacturers)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + manufacturers.Count() + " manufacturers.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "manufacturers-import",
                    new StringContent(JsonConvert.SerializeObject(manufacturers), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending manufacturers after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending manufacturers after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendManufacturerBrandsAsync(List<Brand> brands)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + brands.Count() + " brands.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "manufacturer-brand-import",
                    new StringContent(JsonConvert.SerializeObject(brands), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending brands after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending brands after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        public async System.Threading.Tasks.Task AddCustomerToCategory(string customer_id, string category_id)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to add customer to category.");
                var watch = System.Diagnostics.Stopwatch.StartNew();

                var content = new StringContent("{\n  \"customer\": \"" + customer_id + "\",\n  \"category\": \"" + category_id + "\"\n }", Encoding.UTF8, "application/json");

                var response = await _client.PostAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "customer-categories-relation/", content);
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while adding customer to category after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while adding customer to category after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        public async System.Threading.Tasks.Task<HttpResponseMessage?> AddTranslatorRelation(string objectType, string externalId, string internalId)
        {
            HttpResponseMessage? response = null;
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to add translator relation.");
                var watch = System.Diagnostics.Stopwatch.StartNew();

                var content = new StringContent("{\n  \"object_type\": \"" + objectType + "\",\n  \"external_id\": \"" + externalId + "\",\n  \"internal_id\": " + internalId + "\n}", Encoding.UTF8, "application/json");

                response = await _client.PostAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "translator/add-relation", content);
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while adding translator relation after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while adding translator relation after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
            return response;
        }
        public async System.Threading.Tasks.Task<List<CustomerForExport>> GetListOfCustomers()
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get a list of customers.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response =
                    await _client.GetAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "customers-translator/");
                response.EnsureSuccessStatusCode();

                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting list of customers after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting list of customers after " + watch.ElapsedMilliseconds + " ms.");
                }

                List<CustomerForExport> customers = JsonConvert.DeserializeObject<List<CustomerForExport>>(await response.Content.ReadAsStringAsync());
                return customers;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return new List<CustomerForExport>();
            }
        }
        public async System.Threading.Tasks.Task<string> ChangeCashDocumentStatus(string status, string id)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to change cash document status for id " + id);
                var content = JsonConvert.SerializeObject(new { status = status });
                string uri = String.Format(_wsConfig.B2BWSUrl.Replace("api/", "") + "cash-documents-translator/{0}/", id);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.SendAsync(new HttpRequestMessage(new HttpMethod("PATCH"), uri)
                {
                    Content = new StringContent(content, Encoding.UTF8, "application/json")
                });
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while changing cash document status after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while changing cash document status after " + watch.ElapsedMilliseconds + " ms.");
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return string.Empty;
            }
        }
        public async System.Threading.Tasks.Task<List<CashDocument>> GetListOfCashDocuments(string status)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get a list of cash documents.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response =
                    await _client.GetAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "cash-documents-translator/?status=" + status);
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting list of cash documents after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting list of cash documents after " + watch.ElapsedMilliseconds + " ms.");
                }

                List<CashDocument> documents = JsonConvert.DeserializeObject<List<CashDocument>>(await response.Content.ReadAsStringAsync());
                return documents;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return new List<CashDocument>();
            }
        }
        
        public async System.Threading.Tasks.Task SendUsers(List<User> users)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + users.Count() + " users.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "users-import",
                    new StringContent(JsonConvert.SerializeObject(users), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending users after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending users after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendOrdersAsync(List<Order> orders)
        {
            try
            {
                await ValidateJWTToken();
                IEnumerable<List<Order>> toSend = WSUtilities.SplitList(orders);
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + orders.Count() + " orders.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                int errors = 0;
                foreach (List<Order> p in toSend)
                {
                    var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "orders-import",
                        new StringContent(JsonConvert.SerializeObject(p), Encoding.UTF8, "application/json"));
                    if (!response.IsSuccessStatusCode)
                    {
                        await CreateLogEntryAsync(LogSeverity.Error,
                            "FAILURE while sending a batch of " + p.Count() + " orders; "
                            + await response.Content.ReadAsStringAsync());
                        errors++;
                    }
                }
                watch.Stop();
                await CreateLogEntryAsync(LogSeverity.Info,
                    "Sending orders finished after " + watch.ElapsedMilliseconds + " ms with " + errors + " errors.");
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task<HttpResponseMessage?> CreateExternalOrder(ExternalOrder order)
        {
            HttpResponseMessage? response = null;
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send external order.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                response = await _client.PostAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "create-order",
                    new StringContent(JsonConvert.SerializeObject(order), Encoding.UTF8,
                        "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending external order after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending external order after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
            return response;
        }

        public void Dispose()
        {
            _client?.Dispose();
        }
        
        public async System.Threading.Tasks.Task AlignImages(List<ProductImage> images)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + images.Count() + " images.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "product-images-align",
                    new StringContent(JsonConvert.SerializeObject(images), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending images after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending images after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task TransferDocument(int document_id, string sales_rep_identifier)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to transfer document.");
                var watch = System.Diagnostics.Stopwatch.StartNew();

                var content = new StringContent("{\n  \"document_id\": " + document_id + ",\n  \"sales_rep_identifier\": \"" + sales_rep_identifier + "\"\n}", Encoding.UTF8, "application/json");

                var response = await _client.PostAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "translator/transfer-document", content);
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while adding transferring document after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while adding transferring document after " + watch.ElapsedMilliseconds + " ms.");
                }                
                
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendConditionRelationAsync(List<ConditionRelation> conditions)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + conditions.Count() + " promotions.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "promotions-conndition-relation-import",
                    new StringContent(JsonConvert.SerializeObject(conditions), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending conditions after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending conditions after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendConditionRelationPromotionConditionAsync(List<ConditionRelationPromotionCondition> conditions)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + conditions.Count() + " ConditionRelationPromotionCondition.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "promotions-conndition-relation-promotion-condition-import",
                    new StringContent(JsonConvert.SerializeObject(conditions), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending conndition-relation-promotion-condition after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending conndition-relation-promotion-condition after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendPromotionConditionAsync(List<PromotionCondition> conditions)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + conditions.Count() + " PromotionCondition.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "promotions-promotion-condition-import",
                    new StringContent(JsonConvert.SerializeObject(conditions), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending PromotionCondition after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending PromotionCondition after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendPromotionConditionItemAsync(List<PromotionConditionItem> conditions)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + conditions.Count() + " PromotionConditionItem.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "promotions-promotion-condition-item-import",
                    new StringContent(JsonConvert.SerializeObject(conditions), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending PromotionConditionItem after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending PromotionConditionItem after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendPromotionRewardsAsync(List<PromotionRewards> rewards)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + rewards.Count() + " PromotionRewards.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "promotions-rewards-import",
                    new StringContent(JsonConvert.SerializeObject(rewards), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending PromotionRewards after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending PromotionRewards after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
        
        public async System.Threading.Tasks.Task SendSalesRepresentativesAsync(List<SalesRepresentative> sales_representatives)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + sales_representatives.Count() + " SalesRepresentatives.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "sales-representatives-import",
                    new StringContent(JsonConvert.SerializeObject(sales_representatives), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending SalesRepresentatives after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending SalesRepresentatives after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task<List<CustomerNote>> GetListOfCustomerNotesAsync(string date)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to get list of customer notes for day " + date);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response =
                    await _client.GetAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "customer-notes/?added_at__gte=" + date);
                response.EnsureSuccessStatusCode();
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting list of customer notes after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while getting list of customer notes after " + watch.ElapsedMilliseconds + " ms.");
                }
                List<CustomerNote> customernote = JsonConvert.DeserializeObject<List<CustomerNote>>(await response.Content.ReadAsStringAsync());
                return customernote;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return new List<CustomerNote>();
            }
        }
        
        public async System.Threading.Tasks.Task SendTrendsAsync(List<Trend> trends)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + trends.Count() + " trends.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "trends-import",
                    new StringContent(JsonConvert.SerializeObject(trends), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending trends after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending trends after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task<List<DocumentDownloadRequest>> GetListOfDocumentDownloadRequests()
        {
            try
            {
                await ValidateJWTToken();
                var watch = System.Diagnostics.Stopwatch.StartNew();
                HttpResponseMessage response =
                    await _client.GetAsync(_wsConfig.B2BWSUrl.Replace("api/", "") + "document-download-requests/");
                response.EnsureSuccessStatusCode();
                watch.Stop();

                if (!response.IsSuccessStatusCode)
                {
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while getting list of document download requests after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }

                List<DocumentDownloadRequest> requests = JsonConvert.DeserializeObject<List<DocumentDownloadRequest>>(await response.Content.ReadAsStringAsync());
                return requests;
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
                return new List<DocumentDownloadRequest>();
            }
        }

        public async System.Threading.Tasks.Task<Exception?> SendDocumentDownload(int download_request_id, string path, string fileName)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send file for download " + fileName);
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var fileBytes = File.ReadAllBytes(path);
                var byteArrayContent = new ByteArrayContent(fileBytes);
                var multipartContent = new MultipartFormDataContent();
                multipartContent.Add(byteArrayContent, "pdf_file", fileName);
                multipartContent.Add(new StringContent(download_request_id.ToString()), "download_request_id");

                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "document-download-request-send-file",
                    multipartContent);
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending document for download after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                    return new Exception(await response.Content.ReadAsStringAsync());
                }

                return null;
            }
            catch (Exception ex)
            {
                await CreateLogEntryAsync(LogSeverity.Error, ex.Message, ex);
                return ex;
            }
        }

        public async System.Threading.Tasks.Task SendProductNameTranslationsAsync(List<ProductNameTranslation> productNameTranslations)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + productNameTranslations.Count() + " product name translations.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "product-name-translations-import",
                    new StringContent(JsonConvert.SerializeObject(productNameTranslations), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending product name translations after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending product name translations after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendProductBundleItems(List<ProductBundleItem> bundleItems)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + bundleItems.Count() + " bundle items.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "product-bundle-items-import",
                    new StringContent(JsonConvert.SerializeObject(bundleItems), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending product bundle items after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending product bundle items after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendCoreDictionaries(List<CoreDictionary> coreDictionaries)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + coreDictionaries.Count() + " core dictionaries.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "dictionaries-import",
                    new StringContent(JsonConvert.SerializeObject(coreDictionaries), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending core dictionaries after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending core dictionaries after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }

        public async System.Threading.Tasks.Task SendCoreDictionaryCategories(List<CoreDictionaryCategory> coreDictionaryCategories)
        {
            try
            {
                await ValidateJWTToken();
                await CreateLogEntryAsync(LogSeverity.Info, "About to send " + coreDictionaryCategories.Count() + " core dictionary categories.");
                var watch = System.Diagnostics.Stopwatch.StartNew();
                var response = await _client.PostAsync(_wsConfig.B2BWSUrl + "dictionary-categories-import",
                    new StringContent(JsonConvert.SerializeObject(coreDictionaryCategories), Encoding.UTF8, "application/json"));
                if (!response.IsSuccessStatusCode)
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Error,
                        "FAILURE while sending core dictionary categories after " + watch.ElapsedMilliseconds + " ms; "
                        + await response.Content.ReadAsStringAsync());
                }
                else
                {
                    watch.Stop();
                    await CreateLogEntryAsync(LogSeverity.Info,
                        "Success while sending core dictionary categories after " + watch.ElapsedMilliseconds + " ms.");
                }
            }
            catch (Exception e)
            {
                await CreateLogEntryAsync(LogSeverity.Error, e.Message, e);
            }
        }
    }
}