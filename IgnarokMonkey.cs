using BTD_Mod_Helper;
using BTD_Mod_Helper.Api.Towers;
using BTD_Mod_Helper.Extensions;
using Ignarok.Display;
using Il2CppAssets.Scripts.Models.Bloons.Behaviors;
using Il2CppAssets.Scripts.Models.Bloons.Mod;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities.Behaviors;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Attack;
using Il2CppAssets.Scripts.Models.Towers.Filters;
using Il2CppAssets.Scripts.Models.Towers.Projectiles;
using Il2CppAssets.Scripts.Models.Towers.Projectiles.Behaviors;
using Il2CppAssets.Scripts.Models.TowerSets;
using Il2CppAssets.Scripts.Unity;
using System.Linq;

namespace Ignarok;

internal class IgnarokMonkey : ModTower
{
    public override TowerSet TowerSet => TowerSet.Magic;

    public override string BaseTower => TowerType.CaveMonkey;

    public override bool Use2DModel => true;

    public override int Cost => 540;

    public override string Description => "Forged in the heart of a forgotten volcano, Ignarok wields fire as a weapon. Melee powerhouse, he cleaves through bloon waves, burns layers, and can turn the battlefield into a blazing inferno.";
    public override string DisplayName => "Ignarok";

    public override void ModifyBaseTowerModel(TowerModel towerModel)
    {
        var weaponModel = towerModel.GetWeapon();
        var attackModel = towerModel.GetAttackModel();
        towerModel.radius += 3;
        attackModel.range += 3;
        towerModel.ApplyDisplay<IgnarokDisplay>();
        towerModel.displayScale = 0.5f;
        weaponModel.rate /= 2;
    }
}
internal class T1 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => TOP;

    public override int Tier => 1;

    public override int Cost => 225;

    public override string DisplayName => "Ember Strikes";
    public override string Description => "Attacks ignite bloons, dealing small damage over time.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        var addBehaviorWrapper = Game.instance.model
            .GetTowerFromId("MortarMonkey-002")
            .GetDescendant<AddBehaviorToBloonModel>()
            .Duplicate();

        var dot = addBehaviorWrapper.GetDescendant<DamageOverTimeModel>();
        dot.damage = 1f;
        dot.interval = 1.0f;
        dot.displayLifetime = 1f;

        projectile.AddBehavior(addBehaviorWrapper);
        projectile.UpdateCollisionPassList();
    }
}
internal class T2 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => TOP;

    public override int Tier => 2;

    public override int Cost => 950;

    public override string DisplayName => "Searing Gauntlets";
    public override string Description => "Increases melee range, plus Ignarok's fists melt through 1 more layer. Burn duration increased.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        var addBehaviorWrapper = Game.instance.model
        .GetTowerFromId("MortarMonkey-002")
        .GetDescendant<AddBehaviorToBloonModel>()
        .Duplicate();

        var dot = addBehaviorWrapper.GetDescendant<DamageOverTimeModel>();
        dot.damage = 2f;
        dot.interval = 1.0f;
        dot.displayLifetime = 6f;
        towerModel.IncreaseRange(5);

        projectile.pierce += 1;

        projectile.AddBehavior(addBehaviorWrapper);
        projectile.UpdateCollisionPassList();
    }
}
internal class T3 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => TOP;

    public override int Tier => 3;

    public override int Cost => 3600;

    public override string DisplayName => "Scorched Blades";
    public override string Description => "Blades of living flame tear lanes open.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        var addBehaviorWrapper = Game.instance.model
        .GetTowerFromId("MortarMonkey-002")
        .GetDescendant<AddBehaviorToBloonModel>()
        .Duplicate();

        var dot = addBehaviorWrapper.GetDescendant<DamageOverTimeModel>();
        dot.damage = 4f;
        dot.interval = 0.5f;
        dot.displayLifetime = 6f;

        projectile.GetDescendant<DamageModel>().damage += 10;
        projectile.pierce += 3;

        projectile.AddBehavior(addBehaviorWrapper);
        projectile.UpdateCollisionPassList();
    }
}
internal class T4 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => TOP;

    public override int Tier => 4;

    public override int Cost => 14500;

    public override string DisplayName => "Inferno Crusher";
    public override string Description => "Smashes the bloons with a volcanic blow that melts them instantly.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        var addBehaviorWrapper = Game.instance.model
        .GetTowerFromId("MortarMonkey-002")
        .GetDescendant<AddBehaviorToBloonModel>()
        .Duplicate();

        var dot = addBehaviorWrapper.GetDescendant<DamageOverTimeModel>();
        dot.damage = 4f;
        dot.interval = 0.4f;
        dot.displayLifetime = 6f;

        projectile.GetDescendant<DamageModel>().damage += 15;
        projectile.pierce += 7;

        projectile.AddBehavior(addBehaviorWrapper);
        projectile.UpdateCollisionPassList();
    }
}
internal class T5 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => TOP;

    public override int Tier => 5;

    public override int Cost => 52000;

    public override string DisplayName => "Cataclysm Incarnate";
    public override string Description => "Ignarok becomes a living cataclysm. Every strike is a miniature apocalypse.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        var addBehaviorWrapper = Game.instance.model
        .GetTowerFromId("MortarMonkey-002")
        .GetDescendant<AddBehaviorToBloonModel>()
        .Duplicate();

        var dot = addBehaviorWrapper.GetDescendant<DamageOverTimeModel>();
        dot.damage = 18f;
        dot.interval = 0.4f;
        dot.displayLifetime = 6f;

        projectile.GetDescendant<DamageModel>().damage += 80;
        attack.weapons[0].rate *= 0.6f;

        projectile.AddBehavior(addBehaviorWrapper);
        projectile.UpdateCollisionPassList();
    }
}
internal class M1 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => MIDDLE;

    public override int Tier => 1;

    public override int Cost => 200;

    public override string DisplayName => "Fireball";
    public override string Description => "Fires a powerful, explosive fireball at enemies.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        var projectileOnContact = Game.instance.model.GetTowerFromId("WizardMonkey-010").GetAttackModel(1).Duplicate();
        projectileOnContact.name = "projectileOnContact";
        towerModel.AddBehavior(projectileOnContact);
        projectile.UpdateCollisionPassList();
    }
}
internal class M2 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => MIDDLE;

    public override int Tier => 2;

    public override int Cost => 1200;

    public override string DisplayName => "Lava Burst";
    public override string Description => "A molten bloom explodes from strikes. Increased damaged vs ceramics and MOABs.";
        
    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        projectile.AddBehavior(new DamageModifierForTagModel("DamageModifierForTagModel_Moabs", "Moabs",
            1, 40, false, false));
        projectile.AddBehavior(new DamageModifierForTagModel("", "Ceramic", 1, 3, false, false));
        projectile.AddBehavior(new DamageModifierForTagModel("", "Fortified", 1, 3, false, false));
        projectile.UpdateCollisionPassList();
    }
}
internal class M3 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => MIDDLE;

    public override int Tier => 3;

    public override int Cost => 4200;

    public override string DisplayName => "Magma Flow";
    public override string Description => "Molten trails puddle across the ground, plus hotter fists, damaging bloons even more.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        var projectileOnContact = Game.instance.model.GetTowerFromId("Alchemist-002").GetAttackModel().Duplicate();
        projectileOnContact.name = "puddle";
        towerModel.AddBehavior(projectileOnContact);

        projectile.pierce += 4f;
        projectile.GetDescendant<DamageModel>().damage += 17;
        projectile.UpdateCollisionPassList();
    }
}
internal class M4 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => MIDDLE;

    public override int Tier => 4;

    public override int Cost => 18000;

    public override string DisplayName => "Pyroclastic Storm";
    public override string Description => "Ignarok's fire becomes so hot it burns bloons and push 'em back with hot gas.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;

        var knockback = Game.instance.model.GetTower(TowerType.SuperMonkey, 0, 0, 5)
        .GetDescendant<KnockbackModel>();
        projectile.AddBehavior(knockback);

        projectile.pierce += 18f;
        projectile.GetDescendant<DamageModel>().damage += 45;
        projectile.UpdateCollisionPassList();
    }
}
internal class M5 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => MIDDLE;

    public override int Tier => 5;

    public override int Cost => 60000;

    public override string DisplayName => "Volcanic Apocalypse";
    public override string Description => "Ignarok channels a living volcano; Ignarok answers with eruption.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var attack = towerModel.GetAttackModel();
        var projectile = attack.weapons[0].projectile;
        var ability = Game.instance.model.GetTower(TowerType.MonkeyAce, 0, 5, 0).GetAbility().Duplicate();

        ability.name = "volcanoExplosion";
        ability.displayName = "Volcano Explosion";
        ability.description = "Volcano's awaken. Ignarok answers with eruption.";

        ability.resetCooldownOnTierUpgrade = false;
        ability.GetDescendant<CreateEffectOnAbilityModel>().effectModel.ApplyDisplay<IgnarokAbilityDisplay>();
        ability.RemoveBehavior<GroundZeroBombBuffModel>();

        projectile.pierce += 18f;
        projectile.GetDescendant<DamageModel>().damage += 100;
        towerModel.AddBehavior(ability);
        projectile.UpdateCollisionPassList();
    }
}
internal class B1 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => BOTTOM;

    public override int Tier => 1;

    public override int Cost => 150;

    public override string DisplayName => "Flame Aura";
    public override string Description => "A warm ember glow quickens nearby allies.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var Buff1 = new RangeSupportModel("RangeSupport", true, 0f, 5, "Range:Support", null, false, null, null);
        var Buff2 = new RateSupportModel("RateBuff", 0.9f, true, "Rate:Support", false, 1, null, "RadarScannerBuff", "BuffIconVillage2xx", false);
        towerModel.AddBehavior(Buff2);
        towerModel.AddBehavior(Buff1);
    }
}
internal class B2 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => BOTTOM;

    public override int Tier => 2;

    public override int Cost => 1150;

    public override string DisplayName => "Fire Sight";
    public override string Description => "Allows nearby allies to spot camo bloons. Increased range.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        towerModel.GetDescendants<FilterInvisibleModel>().ForEach(model => model.isActive = false);
        towerModel.AddBehavior(new VisibilitySupportModel("VisibilitySupportModel_", true, "MeerkatSpy:Visibility", false, null, "RadarScannerBuff", "BuffIconVillagex2x"));
        towerModel.IncreaseRange(10);
    }
}
internal class B3 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => BOTTOM;

    public override int Tier => 3;

    public override int Cost => 12500;

    public override string DisplayName => "Treasure Inferno";
    public override string Description => "Ignarok's aura becomes a furnace of wealth. Passive cash generation.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var Buff1 = new RangeSupportModel("RangeSupport", true, 0f, 11, "Range:Support", null, false, null, null);
        var Buff2 = new RateSupportModel("RateBuff", 0.8f, true, "Rate:Support", false, 1, null, "RadarScannerBuff", "BuffIconVillage2xx", false);
        towerModel.AddBehavior(Buff2);
        towerModel.AddBehavior(Buff1);
        var MoneyDee = Game.instance.model.GetTowerFromId("BananaFarm-023").GetAttackModel().Duplicate();
        MoneyDee.name = "BananaFarm_Dee";
        MoneyDee.weapons[0].projectile.GetBehavior<CashModel>().maximum = 20;
        MoneyDee.weapons[0].projectile.GetBehavior<CashModel>().minimum = 14;
        towerModel.AddBehavior(MoneyDee);
        towerModel.IncreaseRange(4);
    }
}
internal class B4 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => BOTTOM;

    public override int Tier => 4;

    public override int Cost => 12500;

    public override string DisplayName => "Fire Banana";
    public override string Description => "Increases passive cash generation by farming fire bananas.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var MoneyDee = Game.instance.model.GetTowerFromId("BananaFarm-024").GetAttackModel().Duplicate();
        MoneyDee.name = "BananaFarm_Dee";
        MoneyDee.weapons[0].projectile.GetBehavior<CashModel>().maximum = 100;
        MoneyDee.weapons[0].projectile.GetBehavior<CashModel>().minimum = 66;
        towerModel.AddBehavior(MoneyDee);
    }
}
internal class B5 : ModUpgrade<IgnarokMonkey>
{
    public override int Path => BOTTOM;

    public override int Tier => 5;

    public override int Cost => 78000;

    public override string DisplayName => "The Blazing Treasury";
    public override string Description => "Money's a problem? Here's the solution.";

    public override void ApplyUpgrade(TowerModel towerModel)
    {
        var MoneyDee = Game.instance.model.GetTowerFromId("BananaFarm-025").GetAttackModel().Duplicate();
        MoneyDee.name = "BananaFarm_Dee";
        MoneyDee.weapons[0].projectile.GetBehavior<CashModel>().maximum = 1200;
        MoneyDee.weapons[0].projectile.GetBehavior<CashModel>().minimum = 720;
        towerModel.AddBehavior(MoneyDee);
    }
}