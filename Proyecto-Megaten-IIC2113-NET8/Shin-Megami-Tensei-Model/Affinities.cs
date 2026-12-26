namespace Shin_Megami_Tensei_Model;

public class Affinities
{
    private Dictionary<string, string> _affinities = new ();

    public Affinities(string phys, string gun, string fire, string ice,
        string elec, string force, string light, string dark)
    {
        _affinities["Phys"] = phys;
        _affinities["Gun"] = gun;
        _affinities["Fire"] = fire;
        _affinities["Ice"] = ice;
        _affinities["Elec"] = elec;
        _affinities["Force"] = force;
        _affinities["Light"] = light;
        _affinities["Dark"] = dark;
        _affinities["Almighty"] = "-";
    }

    public string GetAffinity(string type)
    {
        return _affinities[type];
    }
}