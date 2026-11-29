using System;
using System.Collections.Generic;
using System.Linq;

public class GradeSchool
{
    private Dictionary<string, int> roster = new Dictionary<string, int>();

    public bool Add(string student, int grade)
    {
        if (roster.ContainsKey(student))
        {
            return false;
        }

        roster.Add(student, grade);
        return true;
    }

    public IEnumerable<string> Roster()
    {
        List<string> result = new List<string>();
        List<int> grades = roster.Values.Distinct().ToList();
        grades.Sort();

        foreach (int grade in grades)
        {
            result.AddRange(Grade(grade));
        }

        return result;
    }

    public IEnumerable<string> Grade(int grade)
    {
        List<string> studentsInGrade = new List<string>();

        foreach (KeyValuePair<string, int> pair in roster)
        {
            if (pair.Value == grade)
            {
                studentsInGrade.Add(pair.Key);
            }
        }

        studentsInGrade.Sort();
        return studentsInGrade;
    }
}