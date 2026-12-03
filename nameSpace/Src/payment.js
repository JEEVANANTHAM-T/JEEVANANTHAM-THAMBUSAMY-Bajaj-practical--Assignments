"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
var Payment;
(function (Payment) {
    let COD;
    (function (COD) {
        function makePayment(orderId, customerId, amount) {
            return `Customer id ${customerId} has paid Cash Amonut of INR ${amount} for an Order Id- ${orderId} !!!`;
        }
        COD.makePayment = makePayment;
    })(COD = Payment.COD || (Payment.COD = {}));
    let Wallet;
    (function (Wallet) {
        function makePayment(orderId, customerId, amount, walletName) {
            return `Customer id ${customerId} has paid Cash Amonut of INR ${amount} for an Order Id- ${orderId}  using wallet!!!`;
        }
        Wallet.makePayment = makePayment;
    })(Wallet = Payment.Wallet || (Payment.Wallet = {}));
})(Payment || (Payment = {}));
//Payment.COD.makePayment()
//# sourceMappingURL=payment.js.map