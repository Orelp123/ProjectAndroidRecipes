namespace ProjectAndroidRecipes.Models;

public enum UserRole { User, Admin, Moderator }
public enum UserStatus { Active, Suspended, Blocked }
public enum RecipeStatus { Draft, PendingApproval, Published, Rejected, Hidden }
public enum RecipeDifficulty { Easy, Medium, Hard }
public enum RecipeVisibility { Private, Shared, Public }
public enum ReportStatus { Pending, Dismissed, ContentRemoved, UserWarned }
public enum ReportReason { InappropriateContent, Spam, IncorrectInformation, Other }
public enum MealType { Breakfast, Lunch, Dinner, Snack, Dessert }
public enum MeasurementUnit { None, Gram, Kilogram, Milliliter, Liter, Teaspoon, Tablespoon, Cup, Piece }

