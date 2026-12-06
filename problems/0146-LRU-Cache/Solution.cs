namespace LeetCode.P0146;

public class Solution
{
    public class LRUCache
    {
        private int Capacity;
        private Dictionary<int, int> keyValues = new Dictionary<int, int>();
        private Queue<int> queue = new Queue<int>();

        public LRUCache(int capacity)
        {
            this.Capacity = capacity;
        }

        public int Get(int key)
        {
            if (!keyValues.ContainsKey(key)) return -1;
            else
            {
                if (queue.Peek() == key)
                {
                    queue.Dequeue();
                }
                queue.Enqueue(key);
                return keyValues[key];
            }
        }

        public void Put(int key, int value)
        {
            if (keyValues.Count == Capacity)
            {
                int LeastRecentUsed = queue.Dequeue();
                keyValues.Remove(LeastRecentUsed);
                keyValues[key] = value;
                queue.Enqueue(key);

            }
            else
            {
                keyValues[key] = value;
                queue.Enqueue(key);
            }
        }
    }
}
