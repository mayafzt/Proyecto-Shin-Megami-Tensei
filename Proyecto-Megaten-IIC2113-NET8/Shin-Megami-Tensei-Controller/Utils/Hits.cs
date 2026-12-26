namespace Shin_Megami_Tensei.Utils;
public class Hits
{
    private int _minHits;
    private int _maxHits;
    
    public int CalculateHits(string hits, int usedSkills)
    {
        SeparateHits(hits);

        int rangeSize = _maxHits - _minHits + 1;
        if (rangeSize <= 1)
            return _minHits;

        int offset = usedSkills % rangeSize;
        return _minHits + offset;
    }
    
    private void SeparateHits(string hits)
    {
        string[] parts = hits.Split('-');
        if (parts.Length == 2)
        {
            _minHits = int.Parse(parts[0]);
            _maxHits = int.Parse(parts[1]);
        }
        else
        {
            _minHits = _maxHits = int.Parse(hits);
        }
    }
}
