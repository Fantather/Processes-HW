int? result = null;
if (int.TryParse(args[0], out int firstNum))
{
    if (int.TryParse(args[2], out int secondNum))
    {
        switch (args[1])
        {
            case "+":
                result = firstNum + secondNum;
                break;

            case "-":
                result = firstNum - secondNum;
                break;

            case "*":
                result = firstNum * secondNum;
                break;

            case "/":
                if (secondNum != 0)
                    result = firstNum / secondNum;
                else
                    throw new ArgumentException($"Знаменатель не может быть {secondNum}");

                break;
        }  
    } 
}

Console.WriteLine(result);