abstract class Character
{
    private string characterDescription;
    
    
    protected Character(string characterType)
    {
        characterDescription = characterType;
    }

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable() => false;

    public override string ToString() => "Character is a " + characterDescription;
}

class Warrior : Character
{
    public Warrior() : base("Warrior")
    {
    }

    public override int DamagePoints(Character target) => target.Vulnerable() ? 10 : 6;
}

class Wizard : Character
{
    private bool spellPrepared = false;
    
    public Wizard() : base("Wizard")
    {
    }

    public override bool Vulnerable() => !spellPrepared;
    public override int DamagePoints(Character target) => spellPrepared ? 12 : 3;

    public void PrepareSpell()
    {
        spellPrepared = true;
    }
}
