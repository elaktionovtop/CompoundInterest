/*
C# for Grandchildren: educational console application

Задача: 
Пользователь вводит значения:
	сумму денег,
	процент за период
	число периодов.
Программа выдает накопленную сумму.

Услжнение задачи:
Значение процента не задается,
а задано в программе и зависит от количества периодов, например
	до 3 - 2%
    3 - 6 - 3%
    свыше 6 - 5%

Еще услжнение задачи:
Значение процента зависит от срока и валюты, например
Срок / Валюта			RUR		EUR		UDS
до 3					 2%		 3%		 4%	
3 - 6					 3%      5%	     6%
свыше 6 			     5%      7%	     8%
*/

using static System.Console;

WriteTitle("Вычисление сложного процента");

while(true)
{
    Action();
    string answer = EnterText("Хотите продолжить? (д/н y/n): ");
    if(answer.ToLower() != "д" && answer.ToLower() != "y")
        break;
    WriteLine();
}

ExitApp();

void Action()
{
    double amount = EnterDouble("Введите сумму денег: ");
    int periods = EnterInteger("Введите число периодов: ");
    //double percent = 0;

    //if(periods <= 3)
    //    percent = 2;
    //else if(periods <= 6)
    //    percent = 3;
    //else 
    //    percent = 5;

    //if(periods > 6)
    //    percent = 5;
    //else if(periods > 3)
    //    percent = 3;
    //else
    //    percent = 2;

    double percent = periods <= 3 ? 2 : periods <= 6 ? 3 : 5;

    double receivedAmount = amount * Math.Pow(1 + percent / 100, periods);
    WriteLine($"Накопленная сумма: {receivedAmount:F0}");
}

void WriteTitle(string title)
{
    WriteLine(title);
    WriteLine(new string('-', title.Length));
    WriteLine();
}

void ExitApp()
{
    WriteLine();
    Write("Для выхода нажми Enter");
    ReadLine();
}

string EnterText(string prompt)
{
    Write(prompt);
    return ReadLine();
}

int EnterInteger(string prompt)
{
    string input = EnterText(prompt);
    bool result = int.TryParse(input, out int number);
    while(!result)
    {
        input = EnterText($"Некорректный ввод. {prompt}");
        result = int.TryParse(input, out number);
    }
    return number;
}

double EnterDouble(string prompt)
{
    string input = EnterText(prompt);
    bool result = double.TryParse(input, out double number);
    while(!result)
    {
        input = EnterText($"Некорректный ввод. {prompt}");
        result = double.TryParse(input, out number);
    }
    return number;
}