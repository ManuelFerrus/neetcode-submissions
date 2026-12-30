public class TimeMap {

    Dictionary<string, List<(string, int)>> tm;

    public TimeMap() {
        tm = new Dictionary<string, List<(string, int)>>();
    }
    
    public void Set(string key, string value, int timestamp) {
        if (tm.ContainsKey(key))
        {
            tm[key].Add((value, timestamp));

        }
        else
        {
            tm[key] = new List<(string, int)> { (value, timestamp) };
        }
    }
    
    public string Get(string key, int timestamp) {
        if (!tm.TryGetValue(key, out List<(string feeling, int time)> values))
            return string.Empty;

        int left = 0;
        int right = values.Count - 1;
        string result = string.Empty;

        while (left <= right)
        {
            int mid = left + (right - left) / 2;

            if (values[mid].time <= timestamp)
            {
                result = values[mid].feeling;
                left = mid + 1; // searching in the past
            }
            else
            {
                right = mid - 1;
            }
        }

        return result;
    }
}
