"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var CalculateProfits;
(function (CalculateProfits) {
    let External;
    (function (External) {
        function CalculateProfit(cogs, expense, actualSales, gstPercent) {
            let gstAmount = (actualSales * gstPercent) / 100;
            return actualSales - (cogs + expense + gstAmount);
        }
        External.CalculateProfit = CalculateProfit;
    })(External = CalculateProfits.External || (CalculateProfits.External = {}));
    let Internal;
    (function (Internal) {
        function CalculateProfit(cogs, expense, actualSales) {
            return actualSales - (cogs + expense);
        }
        Internal.CalculateProfit = CalculateProfit;
    })(Internal = CalculateProfits.Internal || (CalculateProfits.Internal = {}));
})(CalculateProfits || (CalculateProfits = {}));
console.log(`Internal Profit :₹${CalculateProfits.Internal.CalculateProfit(10000, 12000, 150000)}`);
console.log(`External Profit :₹${CalculateProfits.External.CalculateProfit(10000, 12000, 150000, 18)}`);
//# sourceMappingURL=Sales.js.map