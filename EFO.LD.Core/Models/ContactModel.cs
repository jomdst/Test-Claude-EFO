using System;
using System.Collections.Generic;
using System.Text;

namespace EFO.LD.Core.Models
{
    public class ContactsModel
    {

        // email
        //firstName
        //lastName
        //address
        //city
        //country
        //state
        //province
        //postcode
        //telephone
        //companyname
        //companysize
        //companyrevenue
        //industry
        //jobtitle
        //job_level__c
        //linkedinurl__c


        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string Jobtitle { get; set; }
        public string Companyname { get; set; }
        public string Companysize { get; set; }
        public string CountryCode { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string Industry { get; set; }        
        public string State { get; set; }
        public string Postcode { get; set; }
        public string Address { get; set; }
        //locations[country]
        public string Country { get; set; }
        //revenues[revenue_range.value]
        public string Companyrevenue { get; set; }
        public string Job_level__c { get; set; }
        //linkedin_profile.profile_handle
        public string Linkedinurl__c { get; set; }
    }
}
