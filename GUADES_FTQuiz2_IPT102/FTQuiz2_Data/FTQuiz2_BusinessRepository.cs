using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using GUADES_FTQuiz2_IPT102.FTQuiz2_Models;

namespace GUADES_FTQuiz2_IPT102.FTQuiz2_Data
{
    /// <summary>
    /// Business profile (About), contact information and owners on Entity Framework:
    /// LINQ over the BusinessProfiles, ContactInfos and Owners DbSets, saved with SaveChanges().
    ///
    /// Pass null (never "") for an image path when no new file was uploaded: the current image is kept.
    /// sortOrder null = "place last" on insert, "keep current" on update.
    /// </summary>
    public class FTQuiz2_BusinessRepository
    {
        private const int SortOrderStep = 10;

        // BusinessProfile and ContactInfo are single-row tables; the row id is always 1.
        private const int SingletonId = 1;

        private readonly FTQuiz2_Db _db;

        public FTQuiz2_BusinessRepository() : this(new FTQuiz2_Db()) { }
        public FTQuiz2_BusinessRepository(FTQuiz2_Db db) { _db = db; }

        // ---- BusinessProfile (singleton row) --------------------------------

        /// <summary>Null when the singleton row is missing.</summary>
        public FTQuiz2_BusinessProfile GetBusinessProfile()
        {
            return _db.Context.BusinessProfiles.AsNoTracking()
                .FirstOrDefault(p => p.BusinessProfileId == SingletonId);
        }

        /// <summary>Business name is required. Null image paths keep the current images. Creates the row if it is missing.</summary>
        public void UpdateBusinessProfile(FTQuiz2_BusinessProfile profile)
        {
            string name = FTQuiz2_Db.NullIfBlank(profile.BusinessName);
            if (name == null) { throw new ArgumentException("Business name is required.", "profile"); }

            FTQuiz2_BusinessProfile row = _db.Context.BusinessProfiles
                .FirstOrDefault(p => p.BusinessProfileId == SingletonId);

            if (row == null)
            {
                row = new FTQuiz2_BusinessProfile { BusinessProfileId = SingletonId };
                _db.Context.BusinessProfiles.Add(row);
            }

            row.BusinessName = name;
            row.Tagline = profile.Tagline;
            row.BrandStory = profile.BrandStory;
            row.Mission = profile.Mission;
            row.Vision = profile.Vision;
            if (profile.AboutImagePath != null) { row.AboutImagePath = profile.AboutImagePath; }
            if (profile.HeroImagePath != null) { row.HeroImagePath = profile.HeroImagePath; }
            row.UpdatedAt = FTQuiz2_Db.Now();

            _db.Context.SaveChanges();
        }

        // ---- ContactInfo (singleton row) ------------------------------------

        /// <summary>Null when the singleton row is missing.</summary>
        public FTQuiz2_ContactInfo GetContactInfo()
        {
            return _db.Context.ContactInfos.AsNoTracking()
                .FirstOrDefault(c => c.ContactInfoId == SingletonId);
        }

        /// <summary>Saves the contact details. A blank email is stored as no email. Creates the row if it is missing.</summary>
        public void UpdateContactInfo(FTQuiz2_ContactInfo contact)
        {
            FTQuiz2_ContactInfo row = _db.Context.ContactInfos
                .FirstOrDefault(c => c.ContactInfoId == SingletonId);

            if (row == null)
            {
                row = new FTQuiz2_ContactInfo { ContactInfoId = SingletonId };
                _db.Context.ContactInfos.Add(row);
            }

            row.Email = FTQuiz2_Db.NullIfBlank(contact.Email);
            row.Phone = contact.Phone;
            row.Address = contact.Address;
            row.FacebookUrl = contact.FacebookUrl;
            row.InstagramUrl = contact.InstagramUrl;
            row.UpdatedAt = FTQuiz2_Db.Now();

            _db.Context.SaveChanges();
        }

        // ---- Owners ----------------------------------------------------------

        public List<FTQuiz2_OwnerInfo> GetOwners()
        {
            return _db.Context.Owners.AsNoTracking()
                .OrderBy(o => o.SortOrder).ThenBy(o => o.OwnerId)
                .ToList();
        }

        public FTQuiz2_OwnerInfo GetOwnerById(int ownerId)
        {
            return _db.Context.Owners.AsNoTracking().FirstOrDefault(o => o.OwnerId == ownerId);
        }

        /// <summary>Adds an owner and returns the new OwnerId. A null sortOrder places the owner last.</summary>
        public int InsertOwner(FTQuiz2_OwnerInfo owner, int? sortOrder)
        {
            string name = FTQuiz2_Db.NullIfBlank(owner.FullName);
            if (name == null) { throw new ArgumentException("Owner name is required.", "owner"); }

            int order = sortOrder ?? ((_db.Context.Owners.Max(o => (int?)o.SortOrder) ?? 0) + SortOrderStep);

            var row = new FTQuiz2_OwnerInfo
            {
                FullName = name,
                Position = owner.Position,
                Bio = owner.Bio,
                Email = owner.Email,
                PhotoPath = owner.PhotoPath,
                SortOrder = order
            };

            _db.Context.Owners.Add(row);
            _db.Context.SaveChanges();
            return row.OwnerId;
        }

        /// <summary>Returns rows affected (0 = the owner no longer exists).</summary>
        public int UpdateOwner(FTQuiz2_OwnerInfo owner, int? sortOrder)
        {
            string name = FTQuiz2_Db.NullIfBlank(owner.FullName);
            if (name == null) { throw new ArgumentException("Owner name is required.", "owner"); }

            FTQuiz2_OwnerInfo row = _db.Context.Owners.FirstOrDefault(o => o.OwnerId == owner.OwnerId);
            if (row == null) { return 0; }

            row.FullName = name;
            row.Position = owner.Position;
            row.Bio = owner.Bio;
            row.Email = owner.Email;
            if (owner.PhotoPath != null) { row.PhotoPath = owner.PhotoPath; }    // null = keep current photo
            if (sortOrder.HasValue) { row.SortOrder = sortOrder.Value; }          // null = keep current order

            _db.Context.SaveChanges();
            return 1;
        }

        public int DeleteOwner(int ownerId)
        {
            FTQuiz2_OwnerInfo row = _db.Context.Owners.FirstOrDefault(o => o.OwnerId == ownerId);
            if (row == null) { return 0; }

            _db.Context.Owners.Remove(row);
            _db.Context.SaveChanges();
            return 1;
        }
    }
}
