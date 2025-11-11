//int[] numbers;

//int[] nums = new int[4];

//int[] nums2 = new int[4] { 1, 2, 3, 5};

//int[] nums3 = new int[] { 1, 2, 3, 5 };

//int[] nums4 = new[] { 1, 2, 3, 5 };

//int[] nums5 ={ 1, 2, 3, 5 };

//int[] nums6 = [ 1, 2, 3, 5 ];

//int[] numbers = [1, 2, 3, 5];
//Console.WriteLine(numbers[3]); //5
//var n = numbers[1]; //2
//Console.WriteLine(n); //2

//numbers[1] = 505;
//Console.WriteLine(numbers[1]); //505


//int[] numbers = [1, 2, 3, 5];
//Console.WriteLine(numbers[6]); //Ошибка

//int[] numbers = [1, 2, 3, 5];
//Console.WriteLine(numbers.Length); // 4

//Console.WriteLine(numbers[numbers.Length - 1]); // 5
//Console.WriteLine(numbers[numbers.Length - 2]); // 3
//Console.WriteLine(numbers[numbers.Length - 3]); // 2

//Console.WriteLine(numbers[^1]);// 5
//Console.WriteLine(numbers[^2]);// 3
//Console.WriteLine(numbers[^3]);// 2

//int[] numbers = [1, 2, 3, 5];
//foreach(int i in  numbers)
//{
//    Console.WriteLine(i);
//}
//for (int i = 0; i < numbers.Length; i++)
//{
//    Console.WriteLine(numbers[i]);
//}
//for (int i = 0; i < numbers.Length; i++)
//{
//    numbers[i] = numbers[i] * 2;
//    Console.WriteLine(numbers[i]);
//}

//int[] numbers = [1, 2, 3, 5];
//int i = 0;
//while (i < numbers.Length)
//{
//    Console.WriteLine(numbers[i]);
//    i++;
//}

//int[] nums1 = [0, 1, 2, 3, 4, 5];
//int[,] nums2 = { { 0, 1, 2}, { 3, 4, 5 } };
//*/

//object[] student = ["Ivan", "Igor", 4, 4.6, 'c'];
//student[4] = 4;
//dynamic[] student2 = ["Ivan", "Igor", 4, 4.6, 'c'];
//student2[4] = 4;
//Console.WriteLine(student[4].GetType());
//Console.WriteLine(student2[4].GetType());

//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
//45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int result = 0;
//foreach (var number in numbers)
//{
//    if(number > 0)
//        result++;
//}
//Console.WriteLine($"Число эл > 0: {result}");

//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
//45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int result = 0;
//for (int i = 0; i < numbers.Length; i++)
//{
//    if (numbers[i] > 0)
//        result++;
//}
//Console.WriteLine($"Число эл > 0: {result}");

//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
//45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int result = 0;
//int i = 0;
//while (i < numbers.Length)
//{
//    if (numbers[i] > 0)
//        result++;
//    i++;
//}
//Console.WriteLine($"Число эл > 0: {result}");

//int[] numbers = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12,
//45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];
//int n = numbers.Length;
//int k = n / 2;
//int temp;
//for (int i = 0; i < k; i++)
//{
//    temp = numbers[i];
//    numbers[i] = numbers[n - i - 1];
//    numbers[n - i - 1] = temp;
//}
//foreach (int i in numbers)
//{
//    Console.WriteLine($"{i} \t");
//}

//int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
//int temp; 
//for (int i = 0;i < nums.Length - 1;i++)
//{
//    for (int j = i+1;j < nums.Length;j++)
//    {
//        if(nums[j] < nums[i])
//        {
//            temp = nums[i];
//            nums[i] = nums[j];
//            nums[j] = temp;
//        }
//    }
//}
//Console.WriteLine("Вывод отсортированного массива");
//for(int i = 0; i < nums.Length;i++)
//{
//    Console.WriteLine(nums[i]);
//}



////List<string> people = new List<string>();
//List<string> people = [];
////List<string> student = new List<string>() { "Иван", "Игорь", "Александр" };
//List<string> student = [ "Иван", "Игорь", "Александр" ];
//var yourStudent = new List<string>(student);

////List<string> stugs = new List<string>(10);
//List<string> stugs = new(10);

//List<string> student = ["Билли", "Игорь", "Степан"];
//string firstStudent = student[0];
//Console.WriteLine(firstStudent);
//student[0] = "Богдан";
//Console.WriteLine(student[0]);
//Console.WriteLine(student.Count);
//foreach(var person in student)
//{
//    Console.WriteLine(person);
//}

//List<string> student = ["Билли", "Игорь", "Степан"];
//student.Add("Van");
//student.AddRange(["Anton", "Denis"]);
//student.Insert(1, "Kirill");
//student.InsertRange(2, ["Mike", "Kate"]);
//student.Insert(7, "Mihail");
//foreach(var person in student)
//{
//    Console.WriteLine(person);
//}

//var people = new List<string>() { "Eugene", "Mike",
//"Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };
//people.RemoveAt(1);
//people.Remove("Tom");
//people.RemoveRange(1, 2);
//people.Clear();
//int[] numbersToReverse = [-1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, -6, -8, 2, 0, 5, -9];

//int n2 = numbersToReverse.Length;
//int k = n2 / 2;
//int temp;

//for (int i2 = 0; i2 < k; i2++)
//{
//    temp = numbersToReverse[i2];
//    numbersToReverse[i2] = numbersToReverse[n2 - i2 - 1];
//    numbersToReverse[n2 - i2 - 1] = temp;
//}

//foreach (int i3 in numbersToReverse)
//{
//    Console.Write($"{i3} \t");
//}
//Console.WriteLine();

//int[] nums = [54, 7, -41, 2, 4, 2, 89, 33, -5, 12];
//int tempSort;

//for (int i4 = 0; i4 < nums.Length - 1; i4++)
//{
//    for (int j = i4 + 1; j < nums.Length; j++)
//    {
//        if (nums[i4] > nums[j])
//        {
//            tempSort = nums[i4];
//            nums[i4] = nums[j];
//            nums[j] = tempSort;
//        }
//    }
//}

//Console.WriteLine("Вывод отсортированного массива");
//for (int i5 = 0; i5 < nums.Length; i5++)
//{
//    Console.WriteLine(nums[i5]);
//}

//List<string> people = new List<string>();
//List<string> people2 = [];

//List<string> student = new List<string> { "Иван", "Игорь", "Александр" };
//List<string> student2 = ["Иван", "Игорь", "Александр"];

//List<string> student3 = ["Иван", "Игорь", "Александр"];
//var yourStudent = new List<string>(student3);

//List<string> student4 = new List<string>(10);

//List<string> student5 = ["Билли", "Игорь", "Степан"];
//string firstStudent = student5[0];
//Console.WriteLine(firstStudent);

//student5[0] = "Богдан";
//Console.WriteLine(student5[0]);

//Console.WriteLine(student5.Count);

//foreach (var person in student5)
//{
//    Console.WriteLine(person);
//}

//List<string> student6 = ["Билли", "Игорь", "Степан"];
//student6.Add("Van");
//student6.AddRange(new[] { "Антон", "Денис" });
//student6.Insert(1, "Кирилл");
//student6.InsertRange(1, new[] { "Mike", "Kate" });

//var peopleList = new List<string>() { "Eugene", "Mike", "Kate", "Tom", "Bob", "Sam", "Tom", "Alice" };
//peopleList.RemoveAt(1);
//peopleList.Remove("Tom");


//// Задание 1
//string[] items = ["sword", "shield", "potion", "sword", "potion", "potion"];

//// Задание 2. Подсчет очков игроков
//int[] scores = [10, 20, 15, 30, 25];
//int totalScore = 0;
//foreach (int score in scores)
//{
//    totalScore += score;
//}
//Console.WriteLine(totalScore);

//// Задание 3
//int[] numbersMax = [1, 3, 7, 2, 5];
//int max = numbersMax[0];
//for (int i = 1; i < numbersMax.Length; i++)
//{
//    if (numbersMax[i] > max)
//        max = numbersMax[i];
//}
//Console.WriteLine(max);

//// Задание 4
//int[] numbersEvenOdd = [1, 2, 3, 4, 5];
//int evenCount = 0;
//int oddCount = 0;
//foreach (int num in numbersEvenOdd)
//{
//    if (num % 2 == 0)
//        evenCount++;
//    else
//        oddCount++;
//}
//Console.WriteLine($"{evenCount} четных и {oddCount} нечетных");

//// Задание 5
//int[] times = [120, 95, 110, 105, 100];
//int minTime = times[0];
//for (int i = 1; i < times.Length; i++)
//{
//    if (times[i] < minTime)
//        minTime = times[i];
//}
//Console.WriteLine(minTime);

//// Задание 6
//string[] results = ["win", "loss", "win", "win", "loss"];
//int wins = 0;
//int losses = 0;
//foreach (string result in results)
//{
//    if (result == "win")
//        wins++;
//    else if (result == "loss")
//        losses++;
//}
//Console.WriteLine($"{wins} победы и {losses} поражения");

//// Задание 7
//int[] gameScores = [15, 20, 25, 30, 10];
//int sum = 0;
//foreach (int score in gameScores)
//{
//    sum += score;
//}
//double average = (double)sum / gameScores.Length;
//Console.WriteLine(average);

//// Задание 8
//List<string> inventory = new List<string> { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
//for (int i = 0; i < inventory.Count; i++)
//{
//    if (inventory[i] == "Ласточка")
//        inventory[i] = "Кошка";
//}
//Console.WriteLine($"[{string.Join(", ", inventory)}]");

// Задание 9
List<string> companions = ["Garrus", "Tali", "Mordin", "Grunt", "Jack"];
List<string> roles = ["Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка"];
for (int i = 0; i < companions.Count; i++)
{
    Console.WriteLine($"{roles[i]}: {companions[i]}");
}

