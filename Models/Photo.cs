namespace TheCameraCaptures.Models;

public sealed record Photo(
    string Title,
    string Category,
    string Subcategory,
    string Location,
    string ImageUrl,
    string AltText);

public static class SamplePhotos
{
    // Replace these sample image URLs with your own files in wwwroot/images.
    public static readonly IReadOnlyList<Photo> All =
    [
        

// Events
        new("HemaRamana's Wedding", "Events", "HemaRamana's Wedding", "Kentucky",
            "/Images/Events/HemaRamana/photo1.jpg", "Wedding celebration"),

        new("HemaRamana's Wedding", "Events", "HemaRamana's Wedding", "Kentucky",
            "/Images/Events/HemaRamana/photo2.jpg", "Wedding celebration"),

        new("HemaRamana's Wedding", "Events", "HemaRamana's Wedding", "Kentucky",
            "/Images/Events/HemaRamana/photo3.jpeg", "Wedding celebration"),

        new("HemaRamana's Wedding", "Events", "HemaRamana's Wedding", "Kentucky",
            "/Images/Events/HemaRamana/photo4.JPG", "Wedding celebration"),

// Babyshoots
        new("Pranad's Birthday", "Events", "Pranad's Birthday", "USA",
            "/Images/Baby/Pranad/photo1.jpg", "Pranad's Birthday"),

        new("Pranad's Birthday", "Events", "Pranad's Birthday", "USA",
            "/Images/Baby/Pranad/photo2.jpg", "Pranad's Birthday"),

        new("Pranad's Birthday", "Events", "Pranad's Birthday", "USA",
            "/Images/Baby/Pranad/photo3.jpg", "Pranad's Birthday"),
            
        new("Anjali's ClickS", "Babyshoots", "Anjali's ClickS", "Kentucky",
            "/Images/Baby/Anjali/photo1.jpg", "Baby portrait"),
        
        new("Anjali's ClickS", "Babyshoots", "Anjali's ClickS", "Kentucky",
            "/Images/Baby/Anjali/photo2.jpg", "Baby portrait"),
             new("Anjali's ClickS", "Babyshoots", "Anjali's ClickS", "Kentucky",
            "/Images/Baby/Anjali/photo3.JPG", "Baby portrait"),
        
        new("Anjali's ClickS", "Babyshoots", "Anjali's ClickS", "Kentucky",
            "/Images/Baby/Anjali/photo4.JPG", "Baby portrait"),
             new("Anjali's ClickS", "Babyshoots", "Anjali's ClickS", "Kentucky",
            "/Images/Baby/Anjali/photo5.JPG", "Baby portrait"),
        
        new("Anjali's ClickS", "Babyshoots", "Anjali's ClickS", "Kentucky",
            "/Images/Baby/Anjali/photo6.JPG", "Baby portrait"),

        
        new("Saisha's Birthday", "Babyshoots", "Saisha's Birthday", "NewJersey",
            "/Images/Baby/Saisha/photo1.jpeg", "Baby portrait"),
        
        new("Saisha's Birthday", "Babyshoots", "Saisha's Birthday", "NewJersey",
            "/Images/Baby/Saisha/photo2.jpeg", "Baby portrait"),

        new("Saisha's Birthday", "Babyshoots", "Saisha's Birthday", "NewJersey",
            "/Images/Baby/Saisha/photo3.jpeg", "Baby portrait"),

        new("Nihira", "Babyshoots", "Nihira's Clicks", "NewJersey",
            "/Images/Baby/Nihira/photo1.jpeg", "Baby portrait"),
        
        new("Nihira", "Babyshoots", "Nihira's Clicks", "NewJersey",
            "/Images/Baby/Nihira/photo2.jpeg", "Baby portrait"),

        new("Rishika's Birthday", "Babyshoots", "Rishika's Birthday", "NewJersey",
            "/Images/Baby/Rishika/photo1.JPG", "Baby portrait"),
        
        new("Rishika's Birthday", "Babyshoots", "Rishika's Birthday", "NewJersey",
            "/Images/Baby/Rishika/photo2.JPG", "Baby portrait"),

        new("Rishika's Birthday", "Babyshoots", "Rishika's Birthday", "NewJersey",
            "/Images/Baby/Rishika/photo3.JPG", "Baby portrait"),
        

        new("Anvi's Shoot", "Babyshoots", "Anvi's Shoot", "USA",
            "/Images/Baby/Anvi/photo1.jpg", "Baby portrait"),
        
        new("Anvi's Shoot", "Babyshoots", "Anvi's Shoot", "USA",
            "/Images/Baby/Anvi/photo2.jpg", "Baby portrait"),

        new("Anvi's Shoot", "Babyshoots", "Anvi's Shoot", "USA",
            "/Images/Baby/Anvi/photo3.jpg", "Baby portrait"),

            new("Anvi's Shoot", "Babyshoots", "Anvi's Shoot", "USA",
            "/Images/Baby/Anvi/photo4.jpeg", "Baby portrait"),

            new("Anvi's Shoot", "Babyshoots", "Anvi's Shoot", "USA",
            "/Images/Baby/Anvi/photo5.jpeg", "Baby portrait"),
// Portraits
            new("Tejasri", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo1.jpeg", "Tejasri portrait"),
            new("Tejasri", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo2.jpg", "Tejasri portrait"),
            new("Tejasri", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo3.jpg", "Tejasri portrait"),
            new("Tejasri", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo4.jpg", "Tejas portrait"),
            
            // new("Tejas", "Portraits", "Portraits", "New Jersey",
            // "/Images/Portraits/photo5.JPG", "Tejas portrait"),
            new("Savitha", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo6.JPG", "Savitha portrait"),
            new("Savitha", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo7.JPG", "Savitha portrait"),
             new("Nikitha", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo8.JPG", "Nikitha portrait"),
            new("Nikitha", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo9.JPG", "Nikitha portrait"),
            new("Savitha", "Portraits", "Portraits", "New Jersey",
            "/Images/Portraits/photo10.JPG", "Savitha portrait")

    ];
}
