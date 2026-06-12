using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using static Program;
using ExchangePriceLib;

class Program
{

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

    static async Task Main(string[] args)
    {

        string getCoinName = "BLUE";

        string getExchangeName = "Phemex";

        ExchangePriceLib.FetchPrice fPrice = new ExchangePriceLib.FetchPrice();

        string price =await fPrice.getCoinPrice(getCoinName, getExchangeName);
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


    static decimal ParseBtcPrice(string responseBody, string exchange)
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
                price = ParseOKXFuturesResponse(responseBody);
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

    static decimal ParseBitfinexResponse(string responseBody)
    {
        decimal price = 0m;

        try
        {

            // Parse the JSON array
            JArray jsonArray = JArray.Parse(responseBody);

            // Access the last element of the array
            JArray lastArray = (JArray)jsonArray.Last;

            // Access the last value within the last array
            double lastValue = (double)lastArray.Last;
            price = Convert.ToDecimal(lastValue);

            // Parse Bitfinex JSON response to extract BTC price
            // Example:

        }
        catch (Exception ex)
        {
            // Handle parsing error
            Console.WriteLine("Error parsing Bitfinex response: " + ex.Message);
        }

        return price;
    }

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
            price = (decimal)responseJson["data"]["ticker"]["last"];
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
            price = (decimal)responseJson["kucoinPrice"];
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
        decimal price = 0m;

        try
        {
            JObject responseJson = JObject.Parse(responseBody);
            // Parse MEXC JSON response to extract BTC price
            // Example:
            price = (decimal)responseJson["mexcPrice"];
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

    static decimal ParseOKXFuturesResponse(string responseBody)
    {
        decimal price = 0m;

        try
        {
            JObject responseJson = JObject.Parse(responseBody);
            // Parse OKX Futures JSON response to extract BTC price
            // Example:
            price = (decimal)responseJson["okxFuturesPrice"];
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
            price = (decimal)responseJson["result"]["BTC_USDT"]["last"];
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


}



