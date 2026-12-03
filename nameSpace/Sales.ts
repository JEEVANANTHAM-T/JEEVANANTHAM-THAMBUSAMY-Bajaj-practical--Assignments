
namespace CalculateProfits
{
export namespace External{


export function CalculateProfit(cogs:number, expense:number, actualSales:number,gstPercent:number) : number
{
    let gstAmount:number= (actualSales*gstPercent)/100;
            return actualSales - (cogs+expense+gstAmount);
}

}

export namespace Internal{


export function CalculateProfit(cogs:number, expense:number, actualSales:number) : number
{
               return actualSales - (cogs+expense);

}

}
}

console.log(`Internal Profit :₹${CalculateProfits.Internal.CalculateProfit(10000, 12000, 150000)}`);
console.log(`External Profit :₹${CalculateProfits.External.CalculateProfit(10000, 12000, 150000, 18)}`)