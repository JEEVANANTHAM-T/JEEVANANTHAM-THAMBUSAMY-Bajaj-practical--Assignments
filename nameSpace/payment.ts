namespace Payment {

  export  namespace COD {

     export   function makePayment(orderId: number, customerId: number, amount: number): string {
            return `Customer id ${customerId} has paid Cash Amonut of INR ${amount} for an Order Id- ${orderId} !!!`
        }
    }
   export namespace Wallet {

     export   function makePayment(orderId: number, customerId: number, amount: number, walletName: string): string {
            return `Customer id ${customerId} has paid Cash Amonut of INR ${amount} for an Order Id- ${orderId}  using wallet!!!`
        }
    }
}

//Payment.COD.makePayment()


