using CryptoSignal.Interface;
using Skender.Stock.Indicators;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace CryptoSignal.Strategies
{
    public record BacktestResult(int Atr, double Mult, decimal FinalEquity, int Trades, int Wins, int Losses, decimal MaxDD, decimal TotalReturnPct);

    public class testStrategy : IStrategy
    {
        public void Basic(List<Quote> quotes, decimal cash2, decimal coin2)
        {
            var results = new List<BacktestResult>();

            // ATR: 3..14, Multiplier: 1.0..7.0 (0.2 adım)
            for (int atr = 3; atr <= 14; atr++)
            {
                for (double mult = 1.0; mult <= 7.0 + 1e-9; mult += 0.2)
                {
                    var r = RunBacktest(quotes, atr, mult);
                    results.Add(r);
                    Console.WriteLine(
                        $"ATR: {atr} | Multiplier: {mult.ToString("F2", CultureInfo.InvariantCulture)} | " +
                        $"Final Equity: {r.FinalEquity.ToString("F2", CultureInfo.InvariantCulture)} | " +
                        $"Trades: {r.Trades} | WinRate: {((r.Trades > 0) ? (decimal)r.Wins / r.Trades : 0m).ToString("P1", CultureInfo.InvariantCulture)} | " +
                        $"MaxDD: {r.MaxDD.ToString("P1", CultureInfo.InvariantCulture)}");
                }
            }

            // En iyi 5
            var top5 = results
                .OrderByDescending(x => x.FinalEquity)
                .ThenBy(x => x.MaxDD)
                .ThenBy(x => x.Trades)
                .Take(100)
                .ToList();

            Console.WriteLine("\n=== TOP 5 by FinalEquity (tie-break: lower MDD, fewer trades) ===");
            foreach (var t in top5)
            {
                Console.WriteLine(
                    $"ATR {t.Atr}, Mult {t.Mult.ToString("F2", CultureInfo.InvariantCulture)} | " +
                    $"Final: {t.FinalEquity.ToString("F2", CultureInfo.InvariantCulture)} | " +
                    $"Trades: {t.Trades}, WinRate: {((t.Trades > 0) ? (decimal)t.Wins / t.Trades : 0m).ToString("P1", CultureInfo.InvariantCulture)} | " +
                    $"MaxDD: {t.MaxDD.ToString("P1", CultureInfo.InvariantCulture)}");
            }

            var maxEq = results.Max(x => x.FinalEquity);
            Console.WriteLine($"\nMax Final Equity: {maxEq.ToString("F2", CultureInfo.InvariantCulture)}");
        }

        public BacktestResult RunBacktest(List<Quote> quotes, int atr, double multiplier)
        {
            // Parametreler
            decimal fee = 0.001m;        // %0.10 komisyon
            decimal initialCash = 100m;
            decimal cash = initialCash;
            decimal units = 0m;
            decimal entryPrice = 0m;

            int trades = 0, wins = 0, losses = 0;

            // MDD için mark-to-market
            decimal equity = initialCash;
            decimal peak = initialCash;
            decimal mdd = 0m;

            var st = quotes.ToSortedCollection()
                .GetSuperTrend(atr, multiplier)
                .RemoveWarmupPeriods(200)
                .ToList();

            var rows = (from x in st
                        join q in quotes on x.Date equals q.Date
                        select new
                        {
                            x.Date,
                            q.Open,
                            q.Close,
                            x.UpperBand,
                            x.LowerBand,
                            x.SuperTrend
                        }).ToList();

            if (rows.Count < 2)
                return new BacktestResult(atr, multiplier, initialCash, 0, 0, 0, 0m, 0m);

            // Yukarı→AL, Aşağı→SAT (ertesi açılış)
            for (int i = 0; i < rows.Count - 1; i++)
            {
                bool upNow = rows[i].LowerBand != null && rows[i].SuperTrend == rows[i].LowerBand;
                bool downNow = rows[i].UpperBand != null && rows[i].SuperTrend == rows[i].UpperBand;

                decimal nextOpen = rows[i + 1].Open;

                if (upNow && cash > 0m)
                {
                    units = (cash * (1m - fee)) / nextOpen;
                    entryPrice = nextOpen;
                    cash = 0m;
                    trades++;
                }
                else if (downNow && units > 0m)
                {
                    decimal grossExit = units * nextOpen;
                    decimal netExit = grossExit * (1m - fee);

                    decimal tradeRetPct = (nextOpen * (1m - fee) - entryPrice) / entryPrice;
                    if (tradeRetPct > 0m) wins++; else losses++;

                    cash += netExit;
                    units = 0m;
                    entryPrice = 0m;
                    trades++;
                }

                // mark-to-market equity
                equity = cash + units * nextOpen;
                if (equity > peak) peak = equity;
                decimal dd = (peak - equity) / peak;
                if (dd > mdd) mdd = dd;
            }

            // Periyot sonunda açık pozisyonu kapat (son kapanış)
            if (units > 0m)
            {
                var last = rows[^1];
                decimal exitPrice = last.Close;
                decimal grossExit = units * exitPrice;
                decimal netExit = grossExit * (1m - fee);

                decimal tradeRetPct = (exitPrice * (1m - fee) - entryPrice) / entryPrice;
                if (tradeRetPct > 0m) wins++; else losses++;

                cash += netExit;
                units = 0m;

                equity = cash;
                if (equity > peak) peak = equity;
                decimal dd = (peak - equity) / peak;
                if (dd > mdd) mdd = dd;
            }

            decimal finalEquity = cash;
            decimal totalReturnPct = (finalEquity - initialCash) / initialCash;

            return new BacktestResult(atr, multiplier, finalEquity, trades, wins, losses, mdd, totalReturnPct);
        }
    }
}
