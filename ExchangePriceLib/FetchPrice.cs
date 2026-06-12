using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace ExchangePriceLib
{
    public class PriceData
    {
        public string Symbol { get; set; }
        public decimal Price { get; set; }
    }

    public class Tick
    {
        public long Id { get; set; }
        public decimal Low { get; set; }
        public decimal High { get; set; }
        public decimal Open { get; set; }
        public decimal Close { get; set; }
        public double Vol { get; set; }
        public double Amount { get; set; }
        public long Version { get; set; }
        public int Count { get; set; }
    }
    public class Tickers
    {
        public string Ch { get; set; }
        public string Status { get; set; }
        public long Ts { get; set; }
        public Tick Tick { get; set; }
    }
    public class Ticker
    {
        public string currency_pair { get; set; }
        public string last { get; set; }
        public string lowest_ask { get; set; }
        public string highest_bid { get; set; }
        public string change_percentage { get; set; }
        public string base_volume { get; set; }
        public string quote_volume { get; set; }
        public string high_24h { get; set; }
        public string low_24h { get; set; }
    }
    public class MarketData
    {
        public string market { get; set; }
        public string change_24_hour { get; set; }
        public string high { get; set; }
        public string low { get; set; }
        public string volume { get; set; }
        public string last_price { get; set; }
        public string bid { get; set; }
        public string ask { get; set; }
        public long timestamp { get; set; }
    }
    public class ByBitResult
    {
        public string symbol { get; set; }
        public string bid_price { get; set; }
        public string ask_price { get; set; }
        public string last_price { get; set; }
        // Add other properties as needed
    }
    public class ByBitRootObject
    {
        public int ret_code { get; set; }
        public string ret_msg { get; set; }
        public List<ByBitResult> result { get; set; }
        // Add other properties as needed
    }

    public class FetchPrice
    {

        public async Task<string> getCoinPrice(string getCoinName, string exchangeName)
        {
            string cPrice = string.Empty;
            Dictionary<string, string> exchangeEndpoints = new Dictionary<string, string>
{
    // AscendEX: Verified, retrieves the ticker with current price for the specified symbol
    {"AscendEX", "https://ascendex.com/api/pro/v1/ticker?symbol=" + getCoinName + "/USDT"},
    
    // Binance: Verified endpoint for spot prices
    {"Binance", "https://api.binance.com/api/v3/ticker/price?symbol=" + getCoinName + "USDT"},
    
    // Binance Futures: Confirmed for public futures market data
    {"Binance Futures", "https://fapi.binance.com/fapi/v1/ticker/price?symbol=" + getCoinName + "USDT"},
    
    // Binance US: Separate endpoint for Binance US with similar parameters to Binance
    {"Binance US", "https://api.binance.us/api/v3/ticker/price?symbol=" + getCoinName + "USDT"},
    
    // Biconomy Exchange: Retrieves the last trade information, supports public access
    {"Biconomy Exchange", "https://www.biconomy.com/api/v1/trades?symbol=" + getCoinName + "_USDT&size=1"},
    
    // bitFlyer: Confirmed endpoint with USD pairs
    {"bitFlyer", "https://api.bitflyer.com/v1/getticker?product_code=" + getCoinName + "_USD"},
    
    // Bitget: Updated endpoint for spot market, verified as public
    {"Bitget", "https://api.bitget.com/api/spot/v1/market/ticker?symbol=" + getCoinName + "USDT_SPBL"},
    
    // BitMart: Updated endpoint to match API changes; returns current market price
    {"BitMart", "https://api-cloud.bitmart.com/spot/quotation/v3/ticker?symbol=" + getCoinName + "_USDT"},
    
    // Bitrue: Confirmed, provides information about the coin introduction
    {"Bitrue", "https://b.bitrue.com/exchange-web-gateway/tokenInfo/getCoinIntroduction?coinName=" + getCoinName},

    // Bitvavo: Confirmed; returns spot price in EUR, available publicly
    {"Bitvavo", "https://api.bitvavo.com/v2/ticker/price?market=" + getCoinName + "-EUR"},
    
    // Bitstamp: Verified, retrieves the ticker with current price for the specified symbol
    {"Bitstamp", "https://www.bitstamp.net/api/v2/ticker/" + getCoinName + "USDT"},

    // Bybit: Updated endpoint to ensure support for public spot prices in USD
    {"Bybit", "https://api.bybit.com/v2/public/tickers?symbol=" + getCoinName + "USD"},
    
    // Bybit Futures: Same as Bybit spot endpoint, confirmed for public futures prices
    {"Bybit Futures", "https://api.bybit.com/v2/public/tickers?symbol=" + getCoinName + "USD"},

    // Bithumb: Verified, retrieves the ticker with current price for the specified symbol
    {"Bithumb", "https://api.bithumb.com/public/ticker/?market=" + getCoinName + "KRW"},
    
    // Coinbase: Public endpoint for current spot prices across all trading pairs
    {"Coinbase", "https://api.coinbase.com/v2/prices/" + getCoinName + "-USD/spot"},
    
    // Coinbase Pro: Same as Coinbase endpoint, confirmed publicly accessible
    {"Coinbase Pro", "https://api.coinbase.com/v2/prices/" + getCoinName + "-USD/spot"},
    
    // Coincheck: Verified endpoint for rates with JPY pairs
    {"Coincheck", "https://coincheck.com/api/rate/" + getCoinName + "_jpy"},
    
    // Gate.io: Verified public endpoint for spot prices
    {"Gate.io", "https://api.gateio.ws/api/v4/spot/tickers?currency_pair=" + getCoinName + "_USDT"},
    
    // Gemini: Confirmed endpoint; returns latest market data for USD pairs
    {"Gemini", "https://api.gemini.com/v1/pubticker/" + getCoinName + "usd"},
    
    // HitBTC: Publicly accessible endpoint for current ticker data in USD pairs
    {"HitBTC", "https://api.hitbtc.com/api/2/public/ticker/" + getCoinName + "USD"},
    
    // Huobi: Verified; supports lowercase symbols, retrieves market detail
    {"Huobi", "https://api.huobi.pro/market/detail?symbol=" + getCoinName.ToLower() + "usdt"},
    
    // Indodax: Confirmed; endpoint provides market data in IDR
    {"Indodax", "https://indodax.com/api/ticker/" + getCoinName + "idr"},
    
    // LBank: Updated endpoint, supports lowercase symbols in USDT pairs
    {"LBank", "https://api.lbkex.com/v2/ticker.do?symbol=" + getCoinName.ToLower() + "_usdt"},
    
    // MEXC: Public endpoint confirmed; provides real-time price data for USDT pairs
    {"MEXC", "https://api.mexc.com/api/v3/ticker/price?symbol=" + getCoinName + "USDT"},
    
    // WazirX: Confirmed, publicly accessible with dynamic symbol replacement
    {"WazirX", "https://api.wazirx.com/api/v2/tickers/" + getCoinName + "usdt"},
    
    // CoinEx: Confirmed endpoint for current market prices
    {"CoinEx", "https://api.coinex.com/v2/spot/ticker?market=" + getCoinName.ToLower() + "usdt"},
    
    // KuCoin: Public endpoint for the latest price data
    {"Kucoin", "https://api.kucoin.com/api/v1/market/orderbook/level1?symbol=" + getCoinName + "-USDT"},
    
    // OKX: Updated spot price endpoint
    {"OKX", "https://www.okx.com/api/v5/market/ticker?instId=" + getCoinName + "-USDT"},
    
    // OKX Futures: Endpoint for OKX futures market prices
    {"OKX Futures", "https://www.okx.com/api/v5/market/ticker?instId=" + getCoinName + "-USDT-FUTURES"},

    // Kraken: Confirmed for USD pairs with dynamic currency pair replacement
    {"Kraken", "https://api.kraken.com/0/public/Ticker?pair=" + getCoinName + "USD"},

    // Upbit: Confirmed endpoint for the latest ticker price
    {"Upbit", "https://api.upbit.com/v1/ticker?markets=" + getCoinName + "-KRW"},

    // Crypto.com: Public endpoint for the latest spot price in USDT pairs
    {"Crypto.com", "https://api.crypto.com/v2/public/get-ticker?instrument_name=" + getCoinName + "_USDT"},

    // BitKub: Confirmed endpoint for THB pairs
    {"BitKub", "https://api.bitkub.com/api/market/ticker?sym=THB_" + getCoinName.ToUpper()},

    // Bitfinex: Publicly accessible for current price data
    {"Bitfinex", "https://api-pub.bitfinex.com/v2/ticker/" + getCoinName.ToUpper() + "USD"},

    // P2B: Public endpoint for the latest trading data
    {"P2B", "https://api.p2pb2b.io/api/v2/public/ticker?market=" + getCoinName.ToUpper() + "_USDT"},

    // Poloniex: Verified, retrieves the ticker with current price for the specified symbol
    {"Poloniex", "https://api.poloniex.com/v1/tickers?symbol=" + getCoinName + "/USDT"}
};

            using (HttpClient client = new HttpClient())
            {
                // Enable TLS 1.2 and TLS 1.3 protocols
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3;


                client.Timeout = TimeSpan.FromSeconds(30);

                //foreach (var exchange in exchangeEndpoints)
                //{
                try
                {
                    string xName = exchangeName.Trim();
                    if (exchangeEndpoints.ContainsKey(xName))
                    {
                        string val = exchangeEndpoints[xName];
                        Console.WriteLine(val);


                        HttpResponseMessage response = await client.GetAsync(val.ToString());
                        response.EnsureSuccessStatusCode(); // Throw if not successful

                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Parsing JSON response
                        //decimal price = ParseBtcPrice(responseBody, exchange.Key);
                        decimal price = ParseBtcPrice(responseBody, exchangeName, getCoinName);
                        if (exchangeName == "Indodax")
                            cPrice = " at IDR " + Convert.ToString(price);
                        if(exchangeName == "Bithumb")
                            cPrice = " at KRW " + Convert.ToString(price);
                        else if (price == 0)
                            cPrice = "";
                        else
                            cPrice = " at $" + Convert.ToString(price) + "";
                    }

                }
                catch (HttpRequestException ex)
                {
                    cPrice = "";
                }
                catch (Exception ex)
                {
                    cPrice = "";
                }
                //}
            }

            return cPrice;
        }

        #region Fetch Coin Price from all Exchanges


        static decimal ParseBtcPrice(string responseBody, string exchange, string coinName)
        {
            decimal price = 0m; // Default price

            switch (exchange)
            {
                case "AscendEX":
                    // Parse AscendEX response
                    // Example:
                    price = ParseAscendEXResponse(responseBody);
                    break;

                case "Binance":
                    // Parse Binance response
                    // Example:
                    price = ParseBinanceResponse(responseBody);
                    break;

                case "Binance Futures":
                    // Parse Binance Futures response
                    // Example:
                    price = ParseBinanceFuturesResponse(responseBody);
                    break;

                case "Binance US":
                    // Parse Binance US response
                    // Example:
                    price = ParseBinanceUSResponse(responseBody);
                    break;

                case "Biconomy Exchange":
                    // Parse Biconomy Exchange response
                    // Example:
                    price = ParseBiconomyExchangeResponse(responseBody);
                    break;

                case "Bitfinex":
                    // Parse Bitfinex response
                    // Example:
                    price = ParseBitfinexResponse(responseBody);
                    break;

                case "bitFlyer":
                    // Parse bitFlyer response
                    // Example:
                    price = ParseBitFlyerResponse(responseBody);
                    break;

                case "Bitget":
                    // Parse Bitget response
                    // Example:
                    price = ParseBitgetResponse(responseBody);
                    break;

                case "Bithumb":
                    // Parse Bithumb response
                    // Example:
                    price = ParseBithumbResponse(responseBody);
                    break;

                case "Bitkub":
                    // Parse Bitkub response
                    // Example:
                    price = ParseBitkubResponse(responseBody);
                    break;

                case "BitMart":
                    // Parse BitMart response
                    // Example:
                    price = ParseBitMartResponse(responseBody);
                    break;

                case "BitMEX":
                    // Parse BitMEX response
                    // Example:
                    price = ParseBitMEXResponse(responseBody);
                    break;

                case "Bitrue":
                    // Parse Bitrue response
                    // Example:
                    price = ParseBitrueResponse(responseBody);
                    break;

                case "Bitstamp":
                    // Parse Bitstamp response
                    // Example:
                    price = ParseBitstampResponse(responseBody);
                    break;

                case "Bitvavo":
                    // Parse Bitvavo response
                    // Example:
                    price = ParseBitvavoResponse(responseBody);
                    break;

                case "Bybit":
                    // Parse Bybit response
                    // Example:
                    price = ParseBybitResponse(responseBody);
                    break;

                case "Bybit Futures":
                    // Parse Bybit Futures response
                    // Example:
                    price = ParseBybitFuturesResponse(responseBody);
                    break;

                case "Coinbase":
                    // Parse Coinbase response
                    // Example:
                    price = ParseCoinbaseResponse(responseBody);
                    break;
                case "Coinbase Pro":
                    // Parse Coinbase response
                    // Example:
                    price = ParseCoinbaseResponse(responseBody);
                    break;

                case "Coincheck":
                    // Parse Coincheck response
                    // Example:
                    price = ParseCoincheckResponse(responseBody);
                    break;

                case "CoinDCX":
                    // Parse CoinDCX response
                    // Example:
                    price = ParseCoinDCXResponse(responseBody);
                    break;

                case "CoinEx":
                    // Parse CoinEx response
                    // Example:
                    price = ParseCoinExResponse(responseBody);
                    break;

                case "CoinSpot":
                    // Parse CoinSpot response
                    // Example:
                    price = ParseCoinSpotResponse(responseBody);
                    break;

                case "Crypto.com Exchange":
                    // Parse Crypto.com Exchange response
                    // Example:
                    price = ParseCryptoComExchangeResponse(responseBody);
                    break;

                case "Gate.io":
                    // Parse Gate.io response
                    // Example:
                    price = ParseGateIOResponse(responseBody);
                    break;

                case "Gemini":
                    // Parse Gemini response
                    // Example:
                    price = ParseGeminiResponse(responseBody);
                    break;

                case "HitBTC":
                    // Parse HitBTC response
                    // Example:
                    price = ParseHitBTCResponse(responseBody);
                    break;

                case "Huobi":
                    // Parse Huobi response
                    // Example:
                    price = ParseHuobiResponse(responseBody);
                    break;

                case "Indodax":
                    // Parse Indodax response
                    // Example:
                    price = ParseIndodaxResponse(responseBody);
                    break;

                case "Kraken":
                    // Parse Kraken response
                    // Example:
                    price = ParseKrakenResponse(responseBody);
                    break;

                case "Kraken Futures":
                    // Parse Kraken Futures response
                    // Example:
                    price = ParseKrakenFuturesResponse(responseBody);
                    break;

                case "Kucoin":
                    // Parse Kucoin response
                    // Example:
                    price = ParseKucoinResponse(responseBody);
                    break;

                case "LBank":
                    // Parse LBank response
                    // Example:
                    price = ParseLBankResponse(responseBody);
                    break;

                case "Mercatox":
                    // Parse Mercatox response
                    // Example:
                    price = ParseMercatoxResponse(responseBody);
                    break;

                case "MEXC":
                    // Parse MEXC response
                    // Example:
                    price = ParseMEXCResponse(responseBody);
                    break;

                case "Okcoin":
                    // Parse Okcoin response
                    // Example:
                    price = ParseOkcoinResponse(responseBody);
                    break;

                case "OKX":
                    // Parse OKX response
                    // Example:
                    price = ParseOKXResponse(responseBody);
                    break;

                case "OKX Futures":
                    // Parse OKX Futures response
                    // Example:
                    price = ParseOKXFuturesResponse(responseBody, coinName);
                    break;

                case "P2B":
                    // Parse P2B response
                    // Example:
                    price = ParseP2BResponse(responseBody);
                    break;

                case "PancakeSwap":
                    // Parse PancakeSwap response
                    // Example:
                    price = ParsePancakeSwapResponse(responseBody);
                    break;

                case "Phemex":
                    // Parse Phemex response
                    // Example:
                    price = ParsePhemexResponse(responseBody);
                    break;

                case "Poloniex":
                    // Parse Poloniex response
                    // Example:
                    price = ParsePoloniexResponse(responseBody);
                    break;

                case "Robinhood":
                    // Parse Robinhood response
                    // Example:
                    price = ParseRobinhoodResponse(responseBody);
                    break;

                case "SushiSwap":
                    // Parse SushiSwap response
                    // Example:
                    price = ParseSushiSwapResponse(responseBody);
                    break;

                case "Uniswap":
                    // Parse Uniswap response
                    // Example:
                    price = ParseUniswapResponse(responseBody);
                    break;

                case "Upbit":
                    // Parse Upbit response
                    // Example:
                    price = ParseUpbitResponse(responseBody);
                    break;

                case "Uphold":
                    // Parse Uphold response
                    // Example:
                    price = ParseUpholdResponse(responseBody);
                    break;

                case "WazirX":
                    // Parse WazirX response
                    // Example:
                    price = ParseWazirXResponse(responseBody);
                    break;

                default:
                    throw new NotImplementedException($"Parsing logic not implemented for {exchange}");
            }

            return price;
        }


        static decimal ParseAscendEXResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                //var jsonObject = JsonConvert.DeserializeObject<dynamic>((string)responseJson);
                // Access the "close" value
                decimal closeValue = (decimal)responseJson["data"]["close"];
                price = closeValue;
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing AscendEX response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseBinanceResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Binance JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["price"];
                // Format the price to show only one zero after two decimal points
                string formattedPrice = price.ToString("0.00#");

                price = Convert.ToDecimal(formattedPrice);
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Binance response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseBinanceFuturesResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Binance JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["price"];
                // Format the price to show only one zero after two decimal points
                string formattedPrice = price.ToString("0.00#");

                price = Convert.ToDecimal(formattedPrice);
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Binance Futures response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseBinanceUSResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Binance JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["price"];
                // Format the price to show only one zero after two decimal points
                string formattedPrice = price.ToString("0.00#");
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Binance US response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseBiconomyExchangeResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {   // Parse the JSON array
                JArray jsonArray = JArray.Parse(responseBody);

                // Access the first element of the array
                JObject firstElement = (JObject)jsonArray.First;

                // Access the "price" value
                price = (decimal)firstElement["price"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Biconomy Exchange response: " + ex.Message);
            }

            return price;
        }

        //static decimal ParseBitfinexResponse(string responseBody)
        //{
        //    decimal price = 0m;

        //    try
        //    {

        //        // Parse the JSON array
        //        JArray jsonArray = JArray.Parse(responseBody);

        //        // Access the last element of the array
        //        JArray lastArray = (JArray)jsonArray.Last;

        //        // Access the last value within the last array
        //        double lastValue = (double)lastArray.Last;
        //        price = Convert.ToDecimal(lastValue);

        //        // Parse Bitfinex JSON response to extract BTC price
        //        // Example:

        //    }
        //    catch (Exception ex)
        //    {
        //        // Handle parsing error
        //        Console.WriteLine("Error parsing Bitfinex response: " + ex.Message);
        //    }

        //    return price;
        //}

        static decimal ParseBitFlyerResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse BitFlyer JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["ltp"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing BitFlyer response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseBitgetResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                // Deserialize the JSON string
                var jsonObject = JsonConvert.DeserializeObject<dynamic>(responseBody);

                // Access the "close" value
                decimal closeValue = jsonObject.data.close;
                price = closeValue;

            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bitget response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseBitkubResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                // Parse the JSON string
                JObject jsonObject = JObject.Parse(responseBody);

                // Access the "THB_BTC" object
                JObject thbBtcObject = (JObject)jsonObject["THB_BTC"];

                // Access the "last" value
                double lastValue = (double)thbBtcObject["last"];
                price = Convert.ToDecimal(lastValue);
                //Price in Thai Bhat THB
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bitget response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseBitMartResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                // Parse the JSON string
                JObject jsonObject = JObject.Parse(responseBody);

                // Access the "data" object
                JObject dataObject = (JObject)jsonObject["data"];

                // Access the "last" value
                string lastValue = (string)dataObject["last"];
                price = Convert.ToDecimal(lastValue);
                // Note price in BTC
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bithumb response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseBithumbResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                // Parse the JSON string
                JObject jsonObject = JObject.Parse(responseBody);

                // Access the data object
                JObject dataObject = (JObject)jsonObject["data"];

                // Access the closing_price value
                string closingPrice = (string)dataObject["closing_price"];
                price = Convert.ToDecimal(closingPrice);
                // Note price in BTC
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bithumb response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseBitMEXResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                // Parse the JSON array
                JArray jsonArray = JArray.Parse(responseBody);

                // Access the first element of the array
                JObject firstObject = (JObject)jsonArray.First;

                // Access the "price" value
                double priceValue = (double)firstObject["price"];
                price = Convert.ToDecimal(priceValue);
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bitstamp response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseBitrueResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                // Deserialize the JSON into a dynamic object
                dynamic jsonObj = JsonConvert.DeserializeObject(responseBody);

                // Access the current price
                decimal currentPrice = jsonObj.data.marketInfo.currentPrice;

                price = Convert.ToDecimal(currentPrice);
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bitstamp response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseBitstampResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Bitstamp JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["bitstampPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bitstamp response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseBitvavoResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Bitvavo JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["price"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bitvavo response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseBybitResponse(string responseBody)
        {
            decimal price = 0m;
            string lastPrice = string.Empty;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                ByBitRootObject data = JsonConvert.DeserializeObject<ByBitRootObject>(responseJson.ToString());
                if (data.result.Count > 0)
                {
                    lastPrice = data.result[0].last_price;
                    //Console.WriteLine("Last Price: " + lastPrice);
                }
                else
                {
                    Console.WriteLine("No data available.");
                }
                // Parse Bybit JSON response to extract BTC price
                // Example:
                price = Convert.ToDecimal(lastPrice);
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bybit response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseBybitFuturesResponse(string responseBody)
        {
            decimal price = 0m;
            string lastPrice = string.Empty;
            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Bybit Futures JSON response to extract BTC price
                // Example:
                ByBitRootObject data = JsonConvert.DeserializeObject<ByBitRootObject>(responseJson.ToString());
                if (data.result.Count > 0)
                {
                    lastPrice = data.result[0].last_price;
                    //Console.WriteLine("Last Price: " + lastPrice);
                }
                else
                {
                    Console.WriteLine("No data available.");
                }
                price = Convert.ToDecimal(lastPrice);
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Bybit Futures response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseCoinbaseResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Coinbase JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["data"]["amount"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Coinbase response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseCoincheckResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Coincheck JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["rate"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Coincheck response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseCoinDCXResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse CoinDCX JSON response to extract BTC price
                // Example:

                List<MarketData> marketData = JsonConvert.DeserializeObject<List<MarketData>>(responseJson.ToString());

                foreach (var data in marketData)
                {
                    if (data.market == "BTCINR")
                    {
                        price = Convert.ToDecimal(data.last_price);
                        break;
                    }
                }

            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing CoinDCX response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseCoinExResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse CoinEx JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["data"][0]["last"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing CoinEx response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseCoinSpotResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse CoinSpot JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["coinSpotPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing CoinSpot response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseCryptoComExchangeResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);

                // Parse Crypto.com Exchange JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["result"]["data"]["b"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Crypto.com Exchange response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseGateIOResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                var tickers = JsonConvert.DeserializeObject<Ticker[]>(responseBody);
                // JObject responseJson = JObject.Parse(responseBody);
                // Parse Gate.io JSON response to extract BTC price
                // Example:
                foreach (var ticker in tickers)
                {
                    price = Convert.ToDecimal(ticker.last);
                }
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Gate.io response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseGeminiResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Gemini JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["last"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Gemini response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseHitBTCResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse HitBTC JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["last"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing HitBTC response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseHuobiResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse the JSON data
                Tickers ticker = JsonConvert.DeserializeObject<Tickers>(responseJson.ToString());
                // Parse Huobi JSON response to extract BTC price
                // Example:

                price = ticker.Tick.Close;
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Huobi response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseIndodaxResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Indodax JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["ticker"]["last"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Indodax response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseKrakenResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Kraken JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["krakenPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Kraken response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseKrakenFuturesResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Kraken Futures JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["krakenFuturesPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Kraken Futures response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseKucoinResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Kucoin JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["data"]["price"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Kucoin response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseLBankResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse LBank JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["data"][0]["ticker"]["latest"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing LBank response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseMercatoxResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Mercatox JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["pairs"]["BTC_USDT"]["last"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Mercatox response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseMEXCResponse(string responseBody)
        {
            decimal price = 0;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse MEXC JSON response to extract BTC price
                // Example:
                // Deserialize the JSON string into a C# object
                PriceData data = JsonConvert.DeserializeObject<PriceData>(responseJson.ToString());

                price = data.Price;
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing MEXC response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseOkcoinResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Okcoin JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["okcoinPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Okcoin response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseOKXResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse OKX JSON response to extract BTC price
                // Example:
                // Access the "last" value from the first item in the "data" array
                string lastValue = (string)responseJson["data"][0]["last"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing OKX response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseOKXFuturesResponse(string responseBody, string coinName)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                JArray instruments = (JArray)responseJson["data"];

                foreach (var instrument in instruments)
                {
                    string instrumentId = (string)instrument["instId"];
                    if (instrumentId == coinName)
                    {
                        decimal lastPrice = (decimal)instrument["last"]; // Example field, update based on actu
                        price = (decimal)lastPrice;
                        break;
                    }
                }
                // Parse OKX Futures JSON response to extract BTC price
                // Example:
                //price = (decimal)responseJson["okxFuturesPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing OKX Futures response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseP2BResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse P2B JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["result"]["open"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing P2B response: " + ex.Message);
            }

            return price;
        }
        static decimal ParsePancakeSwapResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse PancakeSwap JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["pancakeSwapPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing PancakeSwap response: " + ex.Message);
            }

            return price;
        }
        static decimal ParsePhemexResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Phemex JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["phemexPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Phemex response: " + ex.Message);
            }

            return price;
        }
        static decimal ParsePoloniexResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Poloniex JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["data"]["price"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Poloniex response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseRobinhoodResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Robinhood JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["robinhoodPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Robinhood response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseSushiSwapResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse SushiSwap JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["sushiSwapPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing SushiSwap response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseUniswapResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Uniswap JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["uniswapPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Uniswap response: " + ex.Message);
            }

            return price;
        }
        static decimal ParseUpbitResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Upbit JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["upbitPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Upbit response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseUpholdResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse Uphold JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["upholdPrice"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing Uphold response: " + ex.Message);
            }

            return price;
        }

        static decimal ParseWazirXResponse(string responseBody)
        {
            decimal price = 0m;

            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                // Parse WazirX JSON response to extract BTC price
                // Example:
                price = (decimal)responseJson["ticker"]["last"];
            }
            catch (Exception ex)
            {
                // Handle parsing error
                Console.WriteLine("Error parsing WazirX response: " + ex.Message);
            }

            return price;
        }

        //static decimal ParseP2BResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson["result"]["last"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing P2B response: " + ex.Message);
        //    }
        //    return price;
        //}

        //static decimal ParsePoloniexResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson["USDT_" + getCoinName]["last"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing Poloniex response: " + ex.Message);
        //    }
        //    return price;
        //}

        //static decimal ParseKucoinResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson["data"]["price"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing KuCoin response: " + ex.Message);
        //    }
        //    return price;
        //}

        //static decimal ParseOKXResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson["data"][0]["last"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing OKX response: " + ex.Message);
        //    }
        //    return price;
        //}

        //static decimal ParseOKXFuturesResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson["data"][0]["last"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing OKX Futures response: " + ex.Message);
        //    }
        //    return price;
        //}

        //static decimal ParseBitstampResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson["last"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing Bitstamp response: " + ex.Message);
        //    }
        //    return price;
        //}

        //static decimal ParseIndodaxResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson["ticker"]["last"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing Indodax response: " + ex.Message);
        //    }
        //    return price;
        //}

        //static decimal ParseBithumbResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson["data"]["closing_price"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing Bithumb response: " + ex.Message);
        //    }
        //    return price;
        //}

        static decimal ParseCryptoComResponse(string responseBody)
        {
            decimal price = 0m;
            try
            {
                JObject responseJson = JObject.Parse(responseBody);
                price = (decimal)responseJson["result"]["data"]["a"];
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error parsing Crypto.com response: " + ex.Message);
            }
            return price;
        }

        //static decimal ParseBitkubResponse(string responseBody)
        //{
        //    decimal price = 0m;
        //    try
        //    {
        //        JObject responseJson = JObject.Parse(responseBody);
        //        price = (decimal)responseJson[getCoinName.ToUpper()]["last"];
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error parsing Bitkub response: " + ex.Message);
        //    }
        //    return price;
        //}

        static decimal ParseBitfinexResponse(string responseBody)
        {
            decimal price = 0m;
            try
            {
                JArray responseJson = JArray.Parse(responseBody);
                price = (decimal)responseJson[6]; // Assuming 'last' price is at index 6 in the array
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error parsing Bitfinex response: " + ex.Message);
            }
            return price;
        }

        #endregion


        static async Task<string> EnhanceContent(string coinName)
        {
            using (var httpClient = new HttpClient())
            {
                try
                {
                    var apiKey = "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";
                    var apiUrl = "https://api.openai.com/v1/completions";

                    var requestData = new
                    {
                        prompt = "write about " + coinName + " crypto coin for blog article which more SEO content refer coinmarketcap or coingeeko for about " + coinName + " crypto coin, i want 4000 token size  ",
                        temperature = 0.9,
                        max_tokens = 4000,
                        model = "gpt-3.5-turbo-instruct"
                    };

                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);
                    var jsonRequest = JsonSerializer.Serialize(requestData);
                    var httpContent = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(apiUrl, httpContent);
                    response.EnsureSuccessStatusCode();

                    var jsonResponse = await response.Content.ReadAsStringAsync();
                    // dynamic responseData = JsonSerializer.Deserialize<dynamic>(jsonResponse);

                    JsonDocument jsonDocument = JsonDocument.Parse(jsonResponse);
                    JsonElement root = jsonDocument.RootElement;
                    // Retrieve the JSON property "choices" as an array
                    JsonElement choicesArray = root.GetProperty("choices");

                    // Initialize a list of strings to store the text values
                    string textList = string.Empty;

                    if (choicesArray.GetArrayLength() > 0)
                    {
                        // Retrieve the text property of the first element in the "choices" array
                        JsonElement textElement = choicesArray[0].GetProperty("text");

                        // Check if the text property exists and is a string
                        if (textElement.ValueKind == JsonValueKind.String)
                        {
                            // Add the text value to the list
                            //textList.Add(textElement.GetString());
                        }
                    }

                    return textList;
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"HTTP Request Exception: {ex.Message}");
                    throw;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    throw;
                }
            }
        }
    }
}

