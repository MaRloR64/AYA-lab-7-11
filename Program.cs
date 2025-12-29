class CommentAttribute : Attribute
{
    public string Commet { get; }

    public CommentAttribute() { }
    public CommentAttribute(string commet) { this.Commet = commet; }

}
public class Animals
{
    public string Name { get; set; }

    public Animals(string name) { Name = name; }
    public virtual void DoSound()
    {
        Console.WriteLine($"{Name} - молчит");
    }
}
[Comment("Класс коровы")]
public class Korova : Animals
{
    public string Comment;
    

    public Korova(string name,string comment):base(name) { Comment = comment; }
    public override void DoSound()
    {
        Console.WriteLine($"{Name}: {Comment}");
    }
}
[Comment("Класс льва")]
public class Leva : Animals
{
    public string Comment;


    public Leva(string name, string comment) : base(name) { Comment = comment; }
    public override void DoSound()
    {
        Console.WriteLine($"{Name}: {Comment}");
    }
}
[Comment("Класс свинки")]
public class Svinka : Animals
{
    public string Comment;


    public Svinka(string name, string comment) : base(name) { Comment = comment; }
    public override void DoSound()
    {
        Console.WriteLine($"{Name}: {Comment}");
    }
}

public class Program
{
    static void Main()
    {
        Korova Borya = new Korova("Borya","Muuu");
        Leva Alex = new Leva("Alex","Rrrrr");
        Svinka Sonya = new Svinka("Sonya", "Hruu");
       
    }
}