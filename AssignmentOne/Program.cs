Console.WriteLine("Enter Your BillAmount:");
double billAmount=Convert.ToDouble(Console.ReadLine());
double finalPrice;


if (billAmount >= 500)
{
    finalPrice = billAmount - (billAmount * .20);
}
else if (billAmount >= 300 && billAmount <= 499)
{
    finalPrice = billAmount - (billAmount * .10);
}
else 
{
    finalPrice = billAmount; 
}
   Console.WriteLine($"Final Price= {finalPrice}" );