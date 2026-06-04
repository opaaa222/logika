// 1

//int viewerAge = 15;


//bool hasParentalConsent = false;

//if (viewerAge >= 16 && viewerAge <= 120)
//{
//    Console.WriteLine("Shesvla nebadartulia ");


//}
//else if (viewerAge >= 12 && viewerAge < 15 && hasParentalConsent)
//{
//    Console.WriteLine("shesvla nebadartulia mshobeltan erTad ");
//}
//else if (viewerAge >= 12 && viewerAge < 15 && !hasParentalConsent)
//{
//    Console.WriteLine("shesvla nebadartulia mshobeltan erTad ");
//}
//else if (viewerAge <= 0 || viewerAge >= 120)
//{
//    Console.WriteLine("ararealuri asaki");

//}
//else
//{
//    Console.WriteLine("am filmze shesvla akrzaluria ");
//}


//2

using System.ComponentModel;
using System.Globalization;

//string dayNmae = "orshabati";

//switch (dayNmae)
//{
//    case "orshabati":
//        Console.WriteLine("c#");
//        break;
//        case "samshabati":
//        Console.WriteLine("damoukidebeli.");
//        break;
//    case "otxshabati":
//        Console.WriteLine("C#"); 
//        break;

//        case"xutshabati":
//        Console.WriteLine("damoukiidebeli");
//        break;

//    case "paraskebi":
//        Console.WriteLine("C#");
//        break;

//        case "shabati":
//        Console.WriteLine("dasveneba");
//        break;
//    case "kvira":
//        Console.WriteLine("dasveneba");
//        break;

//        default: Console.WriteLine("araswori dgis dasaxeleba ");

//        break;



//}

//3

//Console.WriteLine("pirveli");
//int numberA = int.Parse(Console.ReadLine());

//Console.WriteLine("meore");
//int numberB = int.Parse(Console.ReadLine());

//int nashti = numberA % numberB;
//Console.WriteLine($"{numberA} % {numberB} = {nashti}");
//if (nashti == 0)
//{
//    Console.WriteLine("ricxvi unashtod iyofa ");
//}
//else if (nashti % 2 == 0)
//{
//    Console.WriteLine("ricxvi luwia");
//}
//else
//{
//    Console.WriteLine("ricxvi kentia ");
//}


//4

//int batteryLevel = 15;
//bool isPluggedIn = false; 
//string username = "vano";


//if (batteryLevel < 0 || batteryLevel > 100)
//{
//    Console.WriteLine("elementis ararealuri machvenebeli");
//}

//else if (batteryLevel == 100 && isPluggedIn)
//{
//    Console.WriteLine($"{username}, batarea savsea gamortet ");
//}
//else if (batteryLevel <= 20 && !isPluggedIn)
//{
//    Console.WriteLine($"{username}, jdeba sheaertet");
//}
//else
//{
//    Console.WriteLine("elementi normaluria ");
//}

//5 

//double amountGEL = 100.0;
//string currency = "USD";

//switch (currency)
//{
//    case "USD":
//        double amountUSD = amountGEL / 2.7;
//        Console.WriteLine($"{amountGEL} GEL = {amountUSD} USD");
//        break;
//    case "EUR":
//        double amountEUR = amountGEL / 3.0;
//        Console.WriteLine($"{amountGEL} GEL = {amountEUR} EUR");
//        break;

//    default:
//        Console.WriteLine("araswori valyuta");
//        break;
//}

//string[] sport = { "footboli", "basketboli", "tenisi", "voleiboli", "Boxing", "rugby", "Judo", };

//foreach (string s in sport)
//{
//    Console.WriteLine(s);

//}

//for (int i = 0; i < sport.Length; i++)
//{
//    Console.WriteLine(sport[i]);
//}

//for (int i = 0;i < 3; i++)
//{
//    Console.WriteLine(sport[i]);
//}

//string[] citys = { "tbilisi", "batumi", "kutaisi", "rustavi", "gori", "zugdidi", "samtredia" };

//foreach (string city in citys)
//{
//    Console.WriteLine(city);
//}

//for (int i = 0; i < citys.Length; i++)
//{
//    Console.WriteLine(citys[i]);
//}
//for (int i = 0; i < 5; i++) 
//{
//    Console.WriteLine(citys[i]);
//}

//string[] books = { "mowgli", "harry potter", "lord of the rings", "the hobbit", "game of thrones", "the witcher", "the name of the wind" };

//foreach (string book in books)
//{
//    Console.WriteLine(book);
//}
//for (int i = 0; i < books.Length; i++)
//{
//    Console.WriteLine(books[i]);
//}

//for (int i = 0;i <2; i++) {  Console.WriteLine(books[i]); }

//string[] animals = { "dog", "cat", "lion", "tiger", "elephant", "giraffe", "zebra" };

//foreach (string animal in animals)
//{
//    Console.WriteLine(animal);
//}
//for (int i = 0; i < animals.Length; i++)
//{
//    Console.WriteLine(animals[i]);
//}

//for (int i = 0;i < animals.Length; i += 2)
//{
//    Console.WriteLine(animals[i]);
//}       