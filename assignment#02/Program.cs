namespace assignment_02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question01
            //1- What will this print and explain what happens?

            //double d = 9.99;
            //int x = (int)d;
            //Console.WriteLine(x);

            /*
                 1 - Create a variable of type double.
                 2 - Name the variable d and store the value 9.99 in it
                 3 - Create a variable of type int and name it X.
                 4 - Convert a type of double to an int and store it in x
                 5 - Print the value of X and the result will be 9
            */
            #endregion

            #region Question02
            //2- This code doesn’t compile. Fix it with the smallest change?


            //int n = 5;
            //double d2 = n / 2;
            //Console.WriteLine(d2);


            /*
            Changing the value of n from int to double 
            Print the value of d2 and the result will be 2.5
            */
            #endregion

            #region Question03
            //3- You read a number from user input ..Write the correct line to get age as int. 

            /*
            int age;
            Console.Write("Enter the age : ");
            age = Console.Read();
            */
            #endregion

            #region Question04
            //4- What happens here and why? 

            /*
            string s = "12a";
            int x = int.Parse(s);
            Console.WriteLine(x);
            */

            /*
             error FormatException: The input string '12a' was not in a correct format
             */
            #endregion

            #region Question05
            /*
             5- Complete the code from the previous question so it prints Invalid if conversion into
            int fails, otherwise prints the number
             */

            /*try
            {
                string s = "12a";
                int x = int.Parse(s);
                Console.WriteLine(x);
            }

            catch (Exception e)
            {
                Console.WriteLine("Invalid");
            }*/

            #endregion

            #region Question06
            //6- What will this print and explain why ? 

            /*object o = 10;
            int a = (int)o;
            Console.WriteLine(a + 1);*/

            /*
             ! Boxing !!
               stack               heap
                 o                  10
            The variable 'o' in the stack takes the value of the address in the heap

            ! Unboxing !!
             We take the value from the object, convert it to an int,
              and store it in a variable 'a', which is essentially a stack.

            Finally, we take the value of 'a' in the stack, add 1 to it,
            and print the result =, which is 11.

             */
            #endregion

            #region Question07
            //7- What will this print and explain why and if there is a problem handle it ?

            /*
            object o = 10;
            long x = (long)o;
            Console.WriteLine(x);
            */

            /*
             No result or x value was printed
             InvalidException error

             Since number 10 is of type int, we are trying to unbox it using a long file,
             so it is not possible to unbox it using a file type different from the boxing file type.

             If we want to solve the problem, there are several ways, and the easiest way is to place the 
             letter 'l' next to the value 10 to specify that it is of type 'long'.

             code:
                object o = 10L;
                long x = (long)o;
                Console.WriteLine(x);

             */
            #endregion

            #region Question08
            //8- Fix this to avoid exceptions and print -1 if conversion isn’t possible ?

            /*
            object o = 10;
            long x = o;
            Console.WriteLine(x);
            */

            /*
            First, the value O must be unboxed. Note that the unboxing must be done
            in a try and catch environment so that if the conversion fails, 
            it doesn't throw an error and display what is in the catch.

            code:

            object o = 10;
            long x;

            try
            {
                x = (long)o;
            }
            catch
            {
                x = -1;
            }
            Console.WriteLine(x);

            */
            #endregion

            #region Question09
            //9- What will this print and explain why 

            //string? name = null;
            //Console.WriteLine(name?.Length);

            /*
             It will print a blank line.
             If the value of `name` is `null`, the code will execute if it is not `null`,
             but if it is `null`, it will return `null` without an exception.
             */
            #endregion

            #region Question10
            //10- What will this print and explain the process?

            /*
             string? name2 = null;
             int length = name2?.Length ?? 0;

             First string? Allows assigning the variable null.
             Here, name2 = null; assigns the variable the value null.

            Here, `name2?.Length`, if `name2` is not null, get `Length`.
            If it is null, execute what is at the far right of this section `name2?.Length`,
            which is 0, and store it in the variable `length`.

            */

            #endregion

            #region Question11
            //11- What’s wrong with this “safe” code and how can we solve it ?

            /*
             
             string? s = null;
             int x = int.Parse(s ?? "0");
             Console.WriteLine(x);

            */

            /*
             In this section (string? s), if the user doesn't enter a value, there's no problem. 
            Let's assume the value is null, as in the code.

            It will assign a value to it (s ?? "0"). In this example, 
            we want to convert the entered value to a number.
            In this case, it will convert (string 0) to (int 0) using (int.Parse),
            store it in a variable, and then print it normally.


            The problem arises if the user does not enter any numbers; an error will be recorded.

            To solve this problem, we use TryParse, which returns either true or false. 
            It will be false if no conversion has been performed, and true if a conversion has been performed.
 
             */

            /* 
             string? s = "55";
             int y;
             bool x = int.TryParse(s, out y);
             Console.WriteLine(x);
             Console.WriteLine(y);
            */

            /*
             After passing the code above ^^.

             We entered a text value in (string? s) and used TryParse(s, out y).
             If the transformation was successful, the value is stored in y; if it wasn't,
             it's stored as either true or false in x and then printed.
             */

            #endregion

            #region Question12
            //12- What happens here and if there is a problem, handle it


            /*
             string? s = null;
             Console.WriteLine(s!.Length);
            */

            /*
             In this part, `(string? s)` means that it can be null. Let's assume it is null, as in the code.
             Here, `(s!.Length)` says to check that s is not null, so it will try to find the length of the string.
             It will throw an error.
             (NullReferenceException)
            */

            //To solve the problem, we use (if else).

            /*
              string? s = null;

              if (s != null)
              {
                Console.WriteLine(s.Length);
              }
              else
              {
                Console.WriteLine("No text string"); 
              }
             */

            #endregion

            #region Question13
            //13- What will this print?

            /* 
              string? s = null;
              int x = Convert.ToInt32(s);
              Console.WriteLine(x);
            */

            // Result 0


            #endregion

            #region Question14
            //14- Compare results and explain each result : 

            // string? s = null;

            /*
              int a = int.Parse(s);
              Console.WriteLine(a);
                   
              In this case, an error will occur because s is null.
             */

            /*  
              int b = Convert.ToInt32(s);
              Console.WriteLine(b);

              It will print 0 here because in this case, if it is null, it will print 0 automatically.
            */

            #endregion

            #region Question15

            /*
              string? user = null;
              if (user != null)
              {
                 Console.WriteLine(user.ToUpper());
              }
              else
              {
                 Console.WriteLine("Guest");
              }
            */

            #endregion
        }
    }
}
