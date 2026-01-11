// reset the console
Console.Clear();

// Student GPA Calculator
Console.WriteLine("_____Student GPA Calculator____\n");

// student name
string studentName = "Sophia Johnson";

string course1Name = "English 101";
string course2Name = "Algebra 101";
string course3Name = "Biology 101";
string course4Name = "Computer Science I";
string course5Name = "Psychology 101";

int course1Credit = 3;
int course2Credit = 3;
int course3Credit = 4;
int course4Credit = 4;
int course5Credit = 3;

int course1Grade = 4 * course1Credit;
int course2Grade = 3 * course2Credit;
int course3Grade = 3 * course3Credit;
int course4Grade = 3 * course4Credit;
int course5Grade = 4 * course5Credit;

// calculate total credit hours and total grade points
int totalCreditHours = course1Credit + course2Credit + course3Credit + course4Credit + course5Credit;

// total grade points
int totalGradePoints = course1Grade + course2Grade + course3Grade + course4Grade + course5Grade;

double gpa = (double)totalGradePoints / totalCreditHours;

// print the report
Console.WriteLine($"Student: {studentName} \n");

// print the header
Console.WriteLine("Course\t\t Grade\t Credit Hours");


Console.WriteLine("---------------------------------------");

Console.WriteLine($"{course1Name}\t 4\t {course1Credit}");
Console.WriteLine($"{course2Name}\t 3\t {course2Credit}");
Console.WriteLine($"{course3Name}\t 3\t {course3Credit}");
Console.WriteLine($"{course4Name}\t 3\t {course4Credit}");
Console.WriteLine($"{course5Name}\t 4\t {course5Credit}");
Console.WriteLine("---------------------------------------");
Console.WriteLine($"Total Credit Hours: {totalCreditHours}");
Console.WriteLine($"GPA: {gpa:F2}");