using System.ComponentModel.DataAnnotations;

namespace Stan_Sabina_Lab2.Models;

public class Author
{
    public int ID { get; set; }
    public string AuthorName { get; set; }
    [Display(Name = "Full Name")]
    public string FullName
    {
        get
        {
            return AuthorName;
        }
    }
   public ICollection<Book>? Books { get; set; }
   

}