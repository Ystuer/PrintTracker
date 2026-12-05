using PrintTracker.Domain.Enums;

namespace PrintTracker.Domain.Materials;

public static class MaterialProfileFactory
{
    public static MaterialProfile Create(Material material) => material switch
    {
        Material.PLA => new PlaProfile(),
        Material.PETG => new PetgProfile(),
        Material.ABS => new AbsProfile(),
        Material.TPU => new TpuProfile(),
        Material.Nylon => new NylonProfile(),
        Material.Other => new OtherProfile(),
        _ => throw new ArgumentOutOfRangeException(nameof(material), material, "No profile for this material.")
    };
}
