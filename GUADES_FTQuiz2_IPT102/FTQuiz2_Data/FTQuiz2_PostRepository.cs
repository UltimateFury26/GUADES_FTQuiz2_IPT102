using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data
{
    /// <summary>
    /// Read shape for announcements: the Post columns plus the author's username.
    /// The FTQuiz2_Post entity has no AuthorName column, so the LINQ query projects into this class
    /// (it follows the Post.Author navigation property, which EF turns into a JOIN on Users).
    /// </summary>
    public class FTQuiz2_PostView
    {
        public int PostId { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string AuthorName { get; set; }
    }

    /// <summary>Announcements on Entity Framework: LINQ over the Posts DbSet, saved with SaveChanges().</summary>
    public class FTQuiz2_PostRepository
    {
        private readonly FTQuiz2_Db _db;

        public FTQuiz2_PostRepository() : this(new FTQuiz2_Db()) { }
        public FTQuiz2_PostRepository(FTQuiz2_Db db) { _db = db; }

        private DbSet<FTQuiz2_Post> Posts { get { return _db.Context.Posts; } }

        // Newest first, with the author's username (EF builds the JOIN from p.Author).
        private static IQueryable<FTQuiz2_PostView> ToViews(IQueryable<FTQuiz2_Post> posts)
        {
            return posts
                .OrderByDescending(p => p.CreatedAt).ThenByDescending(p => p.PostId)
                .Select(p => new FTQuiz2_PostView
                {
                    PostId = p.PostId,
                    Title = p.Title,
                    Body = p.Body,
                    IsPublished = p.IsPublished,
                    CreatedAt = p.CreatedAt,
                    UpdatedAt = p.UpdatedAt,
                    AuthorName = p.Author.Username
                });
        }

        // Newest first; only published posts.
        public List<FTQuiz2_PostView> GetPublished()
        {
            return ToViews(Posts.Where(p => p.IsPublished)).ToList();
        }

        public List<FTQuiz2_PostView> GetAll()
        {
            return ToViews(Posts).ToList();
        }

        // null when not found
        public FTQuiz2_PostView GetById(int postId)
        {
            return ToViews(Posts.Where(p => p.PostId == postId)).FirstOrDefault();
        }

        // Returns the new PostId. Title and message are required.
        public int Insert(string title, string body, bool isPublished, int authorId)
        {
            string cleanTitle = FTQuiz2_Db.NullIfBlank(title);
            if (cleanTitle == null || FTQuiz2_Db.NullIfBlank(body) == null)
            {
                throw new ArgumentException("Title and message are required.");
            }

            var row = new FTQuiz2_Post
            {
                Title = cleanTitle,
                Body = body,
                IsPublished = isPublished,
                AuthorId = authorId,
                CreatedAt = FTQuiz2_Db.Now()
            };

            Posts.Add(row);
            _db.Context.SaveChanges();
            return row.PostId;
        }

        // Returns rows affected (0 = the post no longer exists). Title and message are required.
        public int Update(int postId, string title, string body, bool isPublished)
        {
            string cleanTitle = FTQuiz2_Db.NullIfBlank(title);
            if (cleanTitle == null || FTQuiz2_Db.NullIfBlank(body) == null)
            {
                throw new ArgumentException("Title and message are required.");
            }

            FTQuiz2_Post row = Posts.FirstOrDefault(p => p.PostId == postId);
            if (row == null) { return 0; }

            row.Title = cleanTitle;
            row.Body = body;
            row.IsPublished = isPublished;
            row.UpdatedAt = FTQuiz2_Db.Now();
            _db.Context.SaveChanges();
            return 1;
        }

        public int SetPublished(int postId, bool isPublished)
        {
            FTQuiz2_Post row = Posts.FirstOrDefault(p => p.PostId == postId);
            if (row == null) { return 0; }

            row.IsPublished = isPublished;
            row.UpdatedAt = FTQuiz2_Db.Now();
            _db.Context.SaveChanges();
            return 1;
        }

        public int Delete(int postId)
        {
            FTQuiz2_Post row = Posts.FirstOrDefault(p => p.PostId == postId);
            if (row == null) { return 0; }

            Posts.Remove(row);
            _db.Context.SaveChanges();
            return 1;
        }
    }
}
