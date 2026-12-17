//using System.Text.RegularExpressions;

//double[] A = new double[5];
//double[,] B = new double[3, 4];
//Random rnd = new Random();

//for (int i = 0; i < A.Length; i++)
//{
//    Console.Write($"A[{i}] = ");
//    A[i] = double.Parse(Console.ReadLine());
//}

//for (int i = 0; i < 3; i++)
//    for (int j = 0; j < 4; j++)
//        B[i, j] = Math.Round(rnd.NextDouble() * 9 + 1, 2);

//Console.WriteLine("\nA:");
//for (int i = 0; i < A.Length; i++)
//    Console.Write(A[i] + " ");

//Console.WriteLine("\n\nB:");
//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 4; j++)
//        Console.Write($"{B[i, j],6}");
//    Console.WriteLine();
//}

//double max = A[0], min = A[0], sum = 0, prod = 1, evenSumA = 0, oddColSumB = 0;

//for (int i = 0; i < A.Length; i++)
//{
//    if (A[i] > max) max = A[i];
//    if (A[i] < min) min = A[i];
//    sum += A[i];
//    prod *= A[i];
//    if (A[i] % 2 == 0) evenSumA += A[i];
//}

//for (int i = 0; i < 3; i++)
//{
//    for (int j = 0; j < 4; j++)
//    {
//        if (B[i, j] > max) max = B[i, j];
//        if (B[i, j] < min) min = B[i, j];
//        sum += B[i, j];
//        prod *= B[i, j];
//        if (j % 2 != 0) oddColSumB += B[i, j];
//    }
//}

//Console.WriteLine($"\nMax: {max}");
//Console.WriteLine($"Min: {min}");
//Console.WriteLine($"Sum: {Math.Round(sum, 2)}");
//Console.WriteLine($"Prod: {Math.Round(prod, 2)}");
//Console.WriteLine($"Even sum A: {evenSumA}");
//Console.WriteLine($"Odd cols sum B: {Math.Round(oddColSumB, 2)}");






//int[,] arr = new int[5, 5];
//Random rnd = new Random();

//int min = 101, max = -101, minIdx = 0, maxIdx = 0;

//for (int i = 0; i < 5; i++)
//{
//    for (int j = 0; j < 5; j++)
//    {
//        arr[i, j] = rnd.Next(-100, 101);
//        Console.Write($"{arr[i, j],5}");

//        int idx = i * 5 + j;
//        if (arr[i, j] < min) { min = arr[i, j]; minIdx = idx; }
//        if (arr[i, j] > max) { max = arr[i, j]; maxIdx = idx; }
//    }
//    Console.WriteLine();
//}

//int start = Math.Min(minIdx, maxIdx);
//int end = Math.Max(minIdx, maxIdx);
//int sum = 0;

//for (int k = start + 1; k < end; k++)
//    sum += arr[k / 5, k % 5];

//Console.WriteLine($"\nMin: {min}, Max: {max}, Sum: {sum}");







//Console.Write("Text: ");
//string text = Console.ReadLine();
//Console.Write("Shift: ");
//int shift = int.Parse(Console.ReadLine());

//string encrypted = Caesar(text, shift);
//string decrypted = Caesar(encrypted, -shift);

//Console.WriteLine($"Encrypted: {encrypted}");
//Console.WriteLine($"Decrypted: {decrypted}");

//string Caesar(string s, int key)
//{
//    char[] res = s.ToCharArray();
//    for (int i = 0; i < res.Length; i++)
//    {
//        if (res[i] >= 'A' && res[i] <= 'Z')
//            res[i] = (char)('A' + ((res[i] - 'A' + key) % 26 + 26) % 26);
//        else if (res[i] >= 'a' && res[i] <= 'z')
//            res[i] = (char)('a' + ((res[i] - 'a' + key) % 26 + 26) % 26);
//    }
//    return new string(res);
//}







//int[,] a = { { 1, 2 }, { 3, 4 } };
//int[,] b = { { 5, 6 }, { 7, 8 } };
//int num = 3;

//int[,] multNum = new int[2, 2];
//int[,] sum = new int[2, 2];
//int[,] multMat = new int[2, 2];

//for (int i = 0; i < 2; i++)
//{
//    for (int j = 0; j < 2; j++)
//    {
//        multNum[i, j] = a[i, j] * num;
//        sum[i, j] = a[i, j] + b[i, j];
//        for (int k = 0; k < 2; k++)
//            multMat[i, j] += a[i, k] * b[k, j];
//    }
//}

//Console.WriteLine("A * num:");
//Print(multNum);
//Console.WriteLine("A + B:");
//Print(sum);
//Console.WriteLine("A * B:");
//Print(multMat);

//void Print(int[,] m)
//{
//    for (int i = 0; i < m.GetLength(0); i++)
//    {
//        for (int j = 0; j < m.GetLength(1); j++)
//            Console.Write($"{m[i, j],4}");
//        Console.WriteLine();
//    }
//}







//Console.Write("Expression: ");
//string s = Console.ReadLine().Replace(" ", "");

//int result = 0, num = 0, sign = 1;

//for (int i = 0; i < s.Length; i++)
//{
//    if (char.IsDigit(s[i]))
//    {
//        num = num * 10 + (s[i] - '0');
//    }
//    else if (s[i] == '+' || s[i] == '-')
//    {
//        result += sign * num;
//        num = 0;
//        sign = s[i] == '+' ? 1 : -1;
//    }
//}
//result += sign * num;

//Console.WriteLine($"Result: {result}");







//Console.Write("Text: ");
//char[] chars = Console.ReadLine().ToCharArray();
//bool cap = true;

//for (int i = 0; i < chars.Length; i++)
//{
//    if (cap && char.IsLetter(chars[i]))
//    {
//        chars[i] = char.ToUpper(chars[i]);
//        cap = false;
//    }
//    else if (chars[i] == '.' || chars[i] == '!' || chars[i] == '?')
//    {
//        cap = true;
//    }
//}

//Console.WriteLine(new string(chars));





//using System.Text.RegularExpressions;

//string text = @"To be, or not to be, that is the question,
//Whether 'tis nobler in the mind to suffer
//The slings and arrows of outrageous fortune,
//Or to take arms against a sea of troubles,
//And by opposing end them? To die: to sleep;
//No more; and by a sleep to say we end
//The heart-ache and the thousand natural shocks
//That flesh is heir to, 'tis a consummation
//Devoutly to be wish'd. To die, to sleep";

//Console.Write("Forbidden word: ");
//string word = Console.ReadLine();

//string pattern = $@"\b{Regex.Escape(word)}\b";
//int count = Regex.Matches(text, pattern, RegexOptions.IgnoreCase).Count;
//string result = Regex.Replace(text, pattern, new string('*', word.Length), RegexOptions.IgnoreCase);

//Console.WriteLine("\n" + result);
//Console.WriteLine($"\nСтатистика:\n{count} заміни слова {word}.");







//if (args.Length < 2) return;

//string text = args[0];
//int shift = int.Parse(args[1]);
//char[] res = text.ToCharArray();

//for (int i = 0; i < res.Length; i++)
//{
//    if (res[i] >= 'A' && res[i] <= 'Z')
//        res[i] = (char)('A' + ((res[i] - 'A' + shift) % 26 + 26) % 26);
//    else if (res[i] >= 'a' && res[i] <= 'z')
//        res[i] = (char)('a' + ((res[i] - 'a' + shift) % 26 + 26) % 26);
//}

//Console.WriteLine(new string(res));






//if (args.Length < 3) return;

//int rows = int.Parse(args[0]);
//int cols = int.Parse(args[1]);
//int mult = int.Parse(args[2]);

//int[,] arr = new int[rows, cols];
//Random rnd = new Random();

//for (int i = 0; i < rows; i++)
//{
//    for (int j = 0; j < cols; j++)
//    {
//        arr[i, j] = rnd.Next(1, 10) * mult;
//        Console.Write($"{arr[i, j],4}");
//    }
//    Console.WriteLine();
//}