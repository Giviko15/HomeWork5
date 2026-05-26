#region დავალება N1
/*შეამოწმეთ იყოფა თუ არა რიცხვი 5ზე უნაშთოდ. რიცხვი უნდა მიიღოთ
კონსოლიდან.
    Input : 10 Output : Yes
Input : 44 Output : NO
*/
Console.WriteLine("Please write a number:");
var x = Console.ReadLine();
var numberx = int.Parse(x); //ეს მოვიძიე და მჭირდება კოდის განმარტება ცოტა უკეთ
if (numberx % 5 == 0)
{
    Console.WriteLine("YES");
}
else
{
    Console.WriteLine("NO");
}  
#endregion

#region დავალება N2
/*დაწერეთ ისეთი პროგრამა, რომელიც შეასრულებს ჯამის, სხვაობის,
ნამრავლის და გაყოფის მოქმედებები
შენიშვნა
i. გაყოფის და გამოკლების დროს აარჩიეთ უდიდესი და მას
გამოაკელით უმცირესი
ii. თუ უმცირესი რიცხვი იქნება 0 პროგრამამ უნდა გამოიტანოს
შეცდომა 0 გაყოფა არ შეიძლება. */
Console.WriteLine("Number X");
var numx=int.Parse(Console.ReadLine());

Console.WriteLine("Number Y");
var numy=int.Parse(Console.ReadLine());

Console.WriteLine(numx + numy);
if (numx > numy)
{
    Console.WriteLine(numx - numy);
}
else
{
    Console.WriteLine(numy - numx);
}
Console.WriteLine(numx * numy);
if (numx==0 || numy== 0)
{
    Console.WriteLine("Not Allowed To Divide By Zero");
}
else if (numx>numy)
{
    Console.WriteLine(numx / numy);
}
else 
{
    Console.WriteLine(numy / numx);
}

#endregion

#region დავალება N3
/*
 გაუცვალეთ ორ ცვლადს შორის მნიშვნელობები
 */
Console.WriteLine("First Number");
var Firstnumber = int.Parse(Console.ReadLine());

Console.WriteLine("Second Number");
var Secondnumber = int.Parse(Console.ReadLine());

#endregion

#region დავალება N4
/*
 დაწერეთ პროგრამა რომელიც მიიღებს კონსოლიდან 1 რიცხვს და დაბეჭდავს
გამრავლების ტაბულას ამ რიცხვისთვის
a. შენიშვნა : გამოიყენეთ ციკლი.
 */
Console.WriteLine("Enter your number");
var mynumb = int.Parse(Console.ReadLine());


for (int i =1; i<10; i++ )
{
    Console.WriteLine(mynumb*i);
}


#endregion

#region დავალება N5

/*
 დაწერეთ პროგრამა რომელიც იპოვის ყველა ლუწ რიცხვს 1 დან n - მდე და
დაბეჭდავს მათ კვადრატებს .
 */
Console.WriteLine("Enter your number n");
var n=int.Parse(Console.ReadLine());
for (int i = 0; i <n; i++)
{
    if (i % 2 ==0)
    {
        Console.WriteLine(i*i);
    }
}
#endregion