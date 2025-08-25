using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Runtime.Intrinsics.Arm;
using static progam;






class progam
{
    #region 1- where
    public static List<T> where<T>(T[] arr, Func<T, bool> p)
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
            if (p(i))
                list.Add(i);
        }
        return list;
    }
    #endregion
    #region 2-select
    public static List<Tout> select<T, Tout>(T[] arr, Func<T, Tout> p)
    {
        List<Tout> list = new List<Tout>(arr.Length);
        foreach (var i in arr)
        {
            list.Add(p(i));
        }
        return list;
    }
    #endregion
    #region 3-first 
    public static dynamic FirstOrDefault<T>(T[] arr)
    {
        if (arr.Length != 0)
        {
            foreach (var i in arr)
            {
                return i;
                break;
            }
        }
        return 0;
    }
    #endregion
    #region 4-lastOrDefault
    public static dynamic LastOrDefault<T>(T[] arr)
    {
        if (arr.Length != 0)
        {
            for (int i = arr.Length - 1; i > 0; ++i)
            {
                return arr[i];
                break;
            }
        }
        return 0;

    }
    #endregion
    #region 5-take 
    public static void Take<T>(int num, T[] arr)
    {
        for (int i = 0; i < num; ++i)
        {
            Console.WriteLine(arr[i]);
        }

    }

    #endregion
    #region  6-takeLast
    public static void TakeLast<T>(int nums, T[] arr)
    {
        for (int i = arr.Length - nums; i < arr.Length; ++i)
        {
            Console.WriteLine(arr[i]);
        }
    }
    #endregion
    #region 7-TakeWhile
    public static List<T> TakeWhile<T>(T[] arr, Func<T, bool> p)
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
            if (p(i))
            {
                list.Add(i);
            }
            else
            {
                break;
            }
        }
        return list;
    }
    #endregion
    #region   8-skip
    public static void skip<T>(int num, T[] arr)
    {
        for (int i = num; i < arr.Length; ++i)
        {
            Console.WriteLine(arr[i]);
        }
    }
    #endregion
    #region 9-skiplist
    public static void skipLast<T>(int num, T[] arr)
    {
        for (int i = 0; i < arr.Length - num; ++i)
        {
            Console.WriteLine(arr[i]);

        }
    }
    #endregion
    #region 10-skipWhile
    public static List<T> skipWhile<T>(T[] arr, Func<T, bool> p)
    {
        List<T> list = new List<T>();
        bool check = true;
        foreach (var i in arr)
        {
            if (check && p(i))
            {
                continue;
            }
            check = false;
            list.Add(i);
        }
        return list;
    }
    #endregion
    #region 11-singleOrDefault
    public static T SingleOrDefault<T>(T[] arr)
    {
        if (arr.Length == 0)
        {
            return default(T);
        }
        else if (arr.Length == 1)
        {
            return arr[0];
        }
        else
        {
            throw new Exception("The array has one more element ");
        }
    }

    #endregion
    #region 12-orderdBy
    public static List<T> orderedBy<T>(T[] arr) where T : IComparable
    {
        List<T> list = new List<T>(arr);

        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = 0; j < list.Count - i - 1; j++)
            {
                if (list[j].CompareTo(list[j + 1]) > 0)
                {
                    T temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }

        return list;
    }
    #endregion
    #region 13-orderedBydescending
    public static List<T> orderdByDecending<T>(T[] arr) where T : IComparable
    {
        List<T> list = new List<T>(arr);
        for (int i = 0; i < list.Count - 1; ++i)
        {
            for (int j = 0; j < list.Count - i - 1; ++j)
            {
                if (list[j].CompareTo(list[j + 1]) < 0)
                {
                    T temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }
        return list;
    }
    #endregion
    #region 14-Distinct (remove repeated value)
    public static List<T> Distinct<T>(T[] arr)
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
            if (!list.Contains(i))
            {
                list.Add(i);
            }
        }
        return list;
    }

    #endregion
    #region 15-DistinctBy
    public delegate T disitinct<T>(T t);
    public static List<T> DistinctBy<T>(T[] arr, disitinct<T> p)
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
            if (!list.Contains(p(i)))
            {
                list.Add(i);
            }
        }
        return list;
    }    
    #endregion
    #region    16-chunk
    public static void chunk<T>(int size, T[] arr)
    {
        for (int i = 0; i < arr.Length; i += size)
        {
            var list = new List<T>();

            for (int j = i; j < i + size && j < arr.Length; j++)
            {
                list.Add(arr[j]);
            }
            Console.WriteLine($"[{string.Join(", ", list)}]");
        }
    }
    #endregion
    #region  17-selectByIndex
    public static List<Tout> selectIndex<T, Tout>(T[] arr, Func<T, int, Tout> p)
    {
        List<Tout> list = new List<Tout>();
        for (int i = 0; i < arr.Length; ++i) {
            list.Add(p(arr[i], i));
        }
        return list;
    }
    #endregion
    #region 18-Tolist
    public static List<T> Tolist<T>(T[] arr)
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
            list.Add(i);
        }

        return list;
    }
    #endregion
    #region  19-Toarray
    public static T [] ToArray<T>(T[] arr )
        {

        T[] newArr = new T[arr.Length];
        for (int i = 0; i < arr.Length; i++)
        {
            newArr[i] = arr[i]; 
        }
        return newArr;
    }

    #endregion
    #region  20-sum
    public static T sumArr<T>(T[] arr)
    {
        dynamic sum = 0;  
        foreach (var i in arr)
        {
            sum += (dynamic)i; 
        }
        return sum;
    }

    #endregion
    #region  21-avg
    public static T AvgArr<T>(T[] arr)
    {
        dynamic x=sumArr(arr);
        return x / arr.Length;
      
    }
    #endregion
    #region 22-count 
    public static T count<T>(T[] arr)
    {
        dynamic count = 0;
        foreach(var i in arr)
        {
            count++;
        }
       return  count;
    }

    #endregion
    #region 23-max
    public static T max<T>(T[] arr)
    {
        dynamic max = arr[0];
        for(int i = 1; i < arr.Length; ++i)
        {
            if (max <arr[i])
            {
                max = arr[i];
            }
      
        }
        return max;
    }


    #endregion
    #region 24-min
    public static T min<T>(T[] arr)
    {
        dynamic min = arr[0];
        for (int i = 1; i < arr.Length; ++i)
        {
            if (min > arr[i])
            {
                min = arr[i];
            }

        }
        return min;
    }


    #endregion
    #region  25-union
    public static List<T> union<T>(T[] arr, T[] arr1)
    {
        List<T> list = new List<T>();
        foreach(var i in arr)
        {
            if (!list.Contains(i))
                list.Add(i);
        }
        foreach (var i in arr1)
        {
            if (!list.Contains(i))
                list.Add(i);
        }

        return list;

    }

    #endregion
    #region  26-concat
    public static List<T> concat<T>(T[] arr, T[] arr1)
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
                list.Add(i);
        }
        foreach (var i in arr1)
        {
                list.Add(i);
        }

        return list;

    }

    #endregion
    #region  27-intersect
    public static List<T> intersect<T>(T[] arr, T[] arr1) 
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
            if (arr1.Contains(i) && !list.Contains(i)) 
            {
                list.Add(i);
            }
        }
        return list;

    }

    #endregion
    #region 28-All
    public static bool All<T>(T[] arr, Func<T, bool> p)
    {
        foreach (var item in arr)
        {
            if (!p(item))
                return false;
        }
        return true;
    }

    #endregion
    #region  29-except 
    public static List<T> Except<T>(T[] arr, T[]arr1)
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
            if (!arr1.Contains(i) && !list.Contains(i))
            {
                list.Add(i);
            }
        }
        return list;
            }
    #endregion
    #region  30-to dictionary 
    public delegate TKey key<T,TKey>(T t);
    public delegate Tvalue value<T, Tvalue>(T t);
public static Dictionary<TKey,Tvalue> ToDictionary<T,TKey,Tvalue>(T[]arr,key<T,TKey> k,value<T,Tvalue> v)  
    {
        Dictionary<TKey, Tvalue> dic = new Dictionary<TKey, Tvalue>();
        foreach (var i in arr)
        {
            if (!dic.ContainsKey(k(i)))
            {
                dic[k(i)] = v(i);

            }
            else
            {
                throw new Exception("key must be unique");
            }

        }
        return dic;

    }

    #endregion
    #region 31-to hashset

    public static HashSet<T> ToHashset<T>(T[] arr)
    {
        HashSet<T> h = new HashSet<T> { };
        foreach(var i in arr)
        {
            if (!h.Contains(i))
                h.Add(i);
        }
        return h;
    }

    #endregion
    #region  32-Any

    public delegate bool any<T>(T t);
    public static bool Any<T>(T[] arr, any<T> t)
    {
        if (t == null)
           return false;
        
        foreach (var i in arr)
        {
            if (t(i))
                return true;
        }
        return false;

       }

    #endregion
    #region  33-select many

    public delegate IEnumerable<T> Many<T>(T t);

    public static List<T> selectMany<T>(T[] arr, Many<T> t)
    {
        List<T> list = new List<T>();
        foreach (var i in arr)
        {
            foreach (var item in t(i))
            {
                list.Add(item);
            }

        }

        return list;
    }
    #endregion
    #region  34-inner join  (get common factor by id)

    public delegate Tkey join<T,Tkey>(T t);
    public delegate Tresult result<T1, T2, Tresult>(T1 x, T2 y);
   public static  List<Tresult> innerJion<T1,T2,Tkey,Tresult>(T1[] arr, T2[] arr1, join<T1,Tkey> k1, join<T2,Tkey> k2,result<T1,T2,Tresult> r)
    {
        List<Tresult> list = new List<Tresult>();
        foreach (var a in arr)
        {
            foreach (var b in arr1)
            {
                if (object.Equals(k1(a), k2(b)))
                {
                    list.Add(r(a,b));
                }
            }
        }
        return list;
    }

    #endregion
    #region 35-Maxby
    public static T maxBy<T, Tout>(T[] arr, Func<T, Tout> p) where Tout: IComparable<Tout>
    {
        if (arr == null | arr.Length == 0)
            throw new Exception("Array is empty ");

        T max = arr[0];
        Tout maxkey = p(arr[0]);
        foreach (var item in arr)
        {
            var key = p(item);
            if(key.CompareTo(maxkey)>0)
            {
                maxkey = key;
                max = item;
            }
            
        }
        return max;
    }
    #endregion
    #region  36-minby
    public static T minBy<T,Tout> (T[]arr,Func<T,Tout>p) where Tout :IComparable<Tout>
    {
        if (arr == null || arr.Length == 0)
            throw new Exception("Array is empty");
        T min = arr[0];
        Tout minkey = p(arr[0]);
        foreach (var item in arr)
        {
            var key = p(item);
            if (key.CompareTo(minkey) < 0)
            {
                minkey = key;
                min = item;
            }
        }
        return min;
    }

    #endregion
    #region  37-union by

    public static List<T> unionBy<T,Tout>(T[] arr,T[]arr1,Func<T,Tout> p)
    {
        var result = new List<T>();
        var Keys = new HashSet<Tout>();

        foreach (var item in arr.Concat(arr1))
        {
            if (Keys.Add(p(item))) 
            {
                result.Add(item);
            }
        }

        return result;

    }


    #endregion
    #region  38-zip

    public delegate Tout ZipSelector<T1, T2, Tout>(T1 a, T2 b);

    public static List<Tout> zip<T1,T2,Tout>(T1[] arr, T2[] arr1, ZipSelector<T1, T2, Tout>p)
    {
        List<Tout> list = new List<Tout>();
       for (int i = 0; i < arr.Length && i < arr1.Length; ++i)
        {
            list.Add(p(arr[i], arr1[i]));
        }
        return list;
    }

    #endregion



    static void Main()
    {

        int[] numbers = { 1, 2, 3 };

        int[] number = { 0, 2, 3 };
        var result = LastOrDefault(numbers);
        //var result = zip(numbers, number, delegate (int n, int s) {
        //    return $"({n},{s})";
        //});
         Console.WriteLine(result);
        //foreach (var item in result)
        //{
        //    Console.WriteLine(item);
        //}




        //inner join 
        //        var student = new[]
        //         {
        //           new {Id =1,Name="malak"},
        //           new {Id =2, Name="joe "},
        //           new {Id=3,Name="kamal"}

        //        };
        //        var grades = new[]
        //{
        //    new { Id = 1, Grade = "A" },
        //    new { Id = 2, Grade = "B" },
        //    new { Id = 4, Grade = "C" }
        //};

        //       var result = innerJion(
        //    student,
        //    grades,
        //    delegate (dynamic s) { return s.Id; },
        //    delegate (dynamic g) { return g.Id; },
        //    delegate (dynamic s, dynamic g) { return $"{s.Name} - {g.Grade}"; }
        //);

        //foreach (var item in result)
        //{
        //    Console.WriteLine(item);
        //}


        //var result = student.Join(
        //    grades,
        //    s=> s.id,
        //    g=>g.Id,
        //    (s,g)=>new {s.name,g.Grade}
        //    );

        //Console.WriteLine(string.Join(", ", result));

        // var result = selectMany( nums, x=> new int []{ x,x*10});


        //var x= selectIndex(nums, (value, index) => $"Index:{index} => Value:{value}");
        //foreach (var i in x)
        //{
        //    Console.WriteLine(i);
        //    //Console.WriteLine($"[{string.Join(", ", i)}]");
        //}
        // Console.WriteLine("Enter the number: ");
        //int num = int.Parse(Console.ReadLine());
        //TakeLast(num,nums);


        //Take(num,nums);
        //Console.WriteLine(x);

        //var even = where(nums, x => x % 2 == 0);
        //Console.WriteLine(string.Join(" ,", even));
        //Func<int> getRandom = () => new Random().Next(1, 10);

        //Console.WriteLine(getRandom()); // رقم عشوائي بين 1 و 10








    }

}