using Marketplace.Domain.ValueObjects;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
    done: global TODO: позбутися вкладеності в неймспейс
    done: позбутися срнтаксису констант джава MAX_LENGTH -> MaxLength
    done: пофіксити enum'и
    done: додати поля класів для відповідних ід (якшо є поле CompanyId додати відповідне поле класу Company)
    done: доробити ParentId
    done: використати бібліотеку Humanizer створити VO Money
    done: зробити табличку адрес і переймунувати валью об'єкт
    done: додати юзеру апрувд щоб робити його селером може апрувити адмін (по дефолту нулл)
 */

namespace Marketplace.Domain.Entities;
public enum Role
{
    Buyer,
    Seller,
    Moderator,
    Admin
}
public class User : IdentityUser
{
    public EmailVO Email { get; private set; }
    public PasswordVO Password { get; private set; } //VO
    public DateTime? Birthday { get; private set; }
    public Role Role { get; private set; }
    public bool IsApproved { get; private set; }
    public DateTime? ApprovedAt { get; private set; }
    public Guid? ApprovedByUserId { get; private set; }
    public User ApprovedByUser { get; private set; }

    // TODO: поля ідентіті

    public User() { }

    public User(
        //string firstName,
        //string lastName,
        EmailVO email,
        PasswordVO password,
        Role role
        )
    {
        /*if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentNullException(nameof(firstName));
        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentNullException(nameof(lastName));
          */  
        //Id = Guid.NewGuid();
        //FirstName = firstName;
        //LastName = lastName;
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Password = password;
        Birthday = null;
        Role = role;
        ApprovedByUserId = null;

        // TODO: поля ідентіті, валідації
    }

    public void SetBirthday(DateTime birthday)
    {
        Birthday = birthday;
    }
    public void Approve(Guid approvedById)
    {
        IsApproved = true;
        ApprovedAt = DateTime.UtcNow;
        ApprovedByUserId = approvedById;
    }
}
