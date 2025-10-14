using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MunicipalServicesApp.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace PROG3BPOEP1.Models
    {
        // Simple manager demonstrating stacks, queues, dictionary/hash table, sorted dictionary and sets.
        public class EventManager
        {
            // Dictionary for quick ID lookup
            private Dictionary<Guid, EventModel> eventsById = new Dictionary<Guid, EventModel>();

            // SortedDictionary keyed by StartDate for chronological access (acts like priority queue by date)
            private SortedDictionary<DateTime, Queue<EventModel>> eventsByDate = new SortedDictionary<DateTime, Queue<EventModel>>();

            // HashSet for categories (unique)
            private HashSet<string> categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Stack to store recently viewed events (LIFO)
            private Stack<EventModel> recentlyViewed = new Stack<EventModel>();

            // Queue to store announcement feed (FIFO)
            private Queue<EventModel> announcementQueue = new Queue<EventModel>();

            // Search history for recommendation feature: keyword -> count
            private Dictionary<string, int> searchCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            public EventManager() { }

            public void AddEvent(EventModel ev)
            {
                eventsById[ev.Id] = ev;

                // add to sorted dictionary (by StartDate)
                if (!eventsByDate.ContainsKey(ev.StartDate.Date))
                    eventsByDate[ev.StartDate.Date] = new Queue<EventModel>();
                eventsByDate[ev.StartDate.Date].Enqueue(ev);

                // add to categories
                if (!string.IsNullOrWhiteSpace(ev.Category))
                    categories.Add(ev.Category.Trim());

                // announcements queue (latest appended)
                announcementQueue.Enqueue(ev);

                // keep announcement queue bounded (optional): keep last 100
                while (announcementQueue.Count > 200) announcementQueue.Dequeue();
            }

            public IEnumerable<EventModel> GetAllEvents()
            {
                return eventsById.Values.OrderBy(e => e.StartDate);
            }

            public IEnumerable<EventModel> GetEventsByDateRange(DateTime from, DateTime to)
            {
                // leverage sorted dictionary for efficient range
                foreach (var kv in eventsByDate)
                {
                    if (kv.Key < from.Date) continue;
                    if (kv.Key > to.Date) break;
                    foreach (var ev in kv.Value)
                        yield return ev;
                }
            }

            public IEnumerable<EventModel> GetEventsByCategory(string category)
            {
                if (string.IsNullOrWhiteSpace(category)) return Enumerable.Empty<EventModel>();
                return eventsById.Values.Where(e => string.Equals(e.Category, category, StringComparison.OrdinalIgnoreCase)).OrderBy(e => e.StartDate);
            }

            public EventModel GetById(Guid id)
            {
                eventsById.TryGetValue(id, out var ev);
                return ev;
            }

            public IEnumerable<string> GetCategories() => categories.OrderBy(c => c);

            public void RegisterView(EventModel ev)
            {
                if (ev == null) return;
                recentlyViewed.Push(ev);
                // bound stack size
                while (recentlyViewed.Count > 50) recentlyViewed.Pop();
            }

            public IEnumerable<EventModel> GetRecentViews() => recentlyViewed.ToArray();

            public IEnumerable<EventModel> GetAnnouncementFeed(int max = 20)
            {
                return announcementQueue.Reverse().Take(max);
            }

            // --- Recommendation feature (simple frequency-based)
            public void RecordSearch(string query)
            {
                if (string.IsNullOrWhiteSpace(query)) return;
                var tokens = query.Split(new[] { ' ', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var t in tokens)
                {
                    if (!searchCounts.ContainsKey(t)) searchCounts[t] = 0;
                    searchCounts[t]++;
                }
            }

            // Recommend events based on top search tokens or most-searched categories
            public IEnumerable<EventModel> GetRecommendations(int max = 5)
            {
                // pick top tokens
                var topTokens = searchCounts.OrderByDescending(kv => kv.Value).Take(5).Select(kv => kv.Key).ToList();
                var results = new List<EventModel>();

                // first try matching categories
                foreach (var token in topTokens)
                {
                    var catMatches = eventsById.Values.Where(e => string.Equals(e.Category, token, StringComparison.OrdinalIgnoreCase));
                    foreach (var m in catMatches)
                    {
                        if (results.Count >= max) break;
                        if (!results.Contains(m)) results.Add(m);
                    }
                    if (results.Count >= max) break;
                }

                // then try title/description token matches
                if (results.Count < max && topTokens.Any())
                {
                    foreach (var token in topTokens)
                    {
                        var matches = eventsById.Values.Where(e => (e.Title != null && e.Title.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0)
                                                                  || (e.Description != null && e.Description.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0));
                        foreach (var m in matches)
                        {
                            if (results.Count >= max) break;
                            if (!results.Contains(m)) results.Add(m);
                        }
                        if (results.Count >= max) break;
                    }
                }

                // fallback: upcoming events
                if (results.Count < max)
                {
                    var upcoming = eventsById.Values.OrderBy(e => e.StartDate).Where(e => e.StartDate >= DateTime.Now).Take(max - results.Count);
                    foreach (var u in upcoming) if (!results.Contains(u)) results.Add(u);
                }

                return results;
            }
        }
    }
}