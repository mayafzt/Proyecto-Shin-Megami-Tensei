using Shin_Megami_Tensei_Model;
using Shin_Megami_Tensei_View;
using Shin_Megami_Tensei.Affinities;
using Shin_Megami_Tensei.Data.Lists;
using Shin_Megami_Tensei.Factories;
using Shin_Megami_Tensei.Interfaces;

namespace Shin_Megami_Tensei.Utils;

public class DamageMessageManager
{
    private readonly Skill _skill;
    private readonly IView _view;
    private readonly Unit[] _objectives;
    private readonly AffinitiesList _affinities = new ();
    private int _repelAffinities;

    public DamageMessageManager(Skill skill, Unit actualUnit, Unit[] objectives, IView view)
    {
        _skill = skill;
        _view = view;
        _objectives = objectives;
        _repelAffinities = GetRepelAffinitiesAmount(actualUnit);
    }

    private int GetRepelAffinitiesAmount(Unit actualUnit)
    {
        foreach (Unit unit in _objectives)
        {
            string typeAffinity = unit.Affinity.GetAffinity(_skill.Type);
            var affinity = AffinityFactory.Create(typeAffinity, actualUnit, unit, _view);
            if ( unit.Hits > 0 ) _affinities.AddAffinity(affinity);
        }
        return _affinities.CountRepelAffinities();
    }
    
    public void ShowDamagedUnit(IAffinityEffect affinity)
    {
        if (affinity is not RepelAffinity || _repelAffinities == 1)
            affinity.ShowDamagedUnitHp();
        
        else if (affinity is RepelAffinity)
            _repelAffinities -= 1;
            
    }

    
    
    
}