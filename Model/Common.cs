namespace CondoClaims.Model
{
    public enum RoleType
    {
        User,
        Adjuster,
    }
    public enum StatusEnum
    {
        Pending,
        Approved,
        Declined
    }
    public enum LossCategoryAdditionalLivingExpense
    {

        TemporaryHousing,  // Indicates if temporary housing expenses are covered
        Meals,           // Indicates if meal expenses are covered
        Transportation,     // Indicates if transportation costs are covered

    }

    public enum LossCategoryPersonalBelongingsOrStructuralDamage
    {

        Walls,        
        Roof ,           
        Electronics,  
        Furniture 
    }

    public enum LossCategoryPersonalLiability
    {
        BodilyInjury,           // Indicates if bodily injuries caused to others are covered
        PropertyDamageToOthers, // Indicates if damage to others' property is covered
        LegalDefenseCosts       // Indicates if legal defense costs are covered

    }
}
