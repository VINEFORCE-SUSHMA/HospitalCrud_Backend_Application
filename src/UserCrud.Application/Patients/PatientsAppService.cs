using Abp.Application.Services;
using Abp.Domain.Repositories;
using Abp.Runtime.Validation;
using Abp.UI;
using AutoMapper.Internal.Mappers;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;
using UserCrud.Patients.Dto;

namespace UserCrud.Patients
{
    public class PatientsAppService : ApplicationService, IPatientsAppService
    {
        private readonly IRepository<Patient, long> _patientRepository;

        public PatientsAppService(IRepository<Patient, long> patientRepository)
        {
            _patientRepository = patientRepository;
        }





        public async Task<List<PatientsDto>> GetAllPatientsAsync()
        {
            try
            {
                var patients = await _patientRepository.GetAllListAsync();
                var data = ObjectMapper.Map<List<PatientsDto>>(patients);
                return data;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(
                    "System Error",
                    "Something went wrong while retrieving patients. Please try again."
                );
            }
        }




        public async Task<PatientsDto> GetPatientByIdAsync(long Id)
        {

            try
            {
                var patient = await _patientRepository.GetAsync(Id);
                var data = ObjectMapper.Map<PatientsDto>(patient);
                return data;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(
                    "Not Found",
                    $"Patient with ID '{Id}' does not exist."
                );
            }
        }




        public async Task<PatientsDto> CreatePatientAsync(CreatePatientsDto input)
        {
            try
            {
                var patientExists = await _patientRepository.GetAll()
                   .AnyAsync(p => p.PatientCode == input.PatientCode);

                if (patientExists)
                {
                    throw new UserFriendlyException(
                        "Duplicate Patient Code",
                        $"Patient code '{input.PatientCode}' already exists."
                    );
                }


                var emailExists = await _patientRepository.GetAll()
                    .AnyAsync(p => p.Email == input.Email);
                if (emailExists)
                {
                    throw new UserFriendlyException(
                        "Duplicate Email",
                        $"Email '{input.Email}' is already associated with another patient."
                    );
                }

                var patient = ObjectMapper.Map<Patient>(input);
                var createdPatient = await _patientRepository.InsertAsync(patient);
                return ObjectMapper.Map<PatientsDto>(createdPatient);
            }
            catch (UserFriendlyException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(
                    "System Error",
                    "Something went wrong while creating patient. Please try again."
                );
            }
        }






        public async Task<PatientsDto> UpdatePatientAsync(UpdatePatientsDto input)
        {
            try
            {
                var patient = await _patientRepository.GetAsync(input.Id);
                ObjectMapper.Map(input, patient);
                var updatedPatient = await _patientRepository.UpdateAsync(patient);
                var data = ObjectMapper.Map<PatientsDto>(updatedPatient);
                return data;
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(
                    "System Error",
                    "Something went wrong while updating patient. Please try again."
                );
            }
        }






        public async Task DeletePatientAsync(long Id)
        {
            try
            {
                await _patientRepository.DeleteAsync(Id);
            }
            catch (Exception ex)
            {
                throw new UserFriendlyException(
                    "System Error",
                    "Something went wrong while deleting patient. Please try again."
                );
            }
        }
        -

        // ================= PHOTO SAVE METHOD =================
        private async Task<string> SavePhoto(IFormFile photo)
        {
            var uploadPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot", "uploads");

            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var fileName = Guid.NewGuid() + Path.GetExtension(photo.FileName);
            var filePath = Path.Combine(uploadPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            return "/uploads/" + fileName;
        }
        //public async Task<List<PatientsDto>> SearchPatientsAsync(string query)
        //{
        //    if (string.IsNullOrWhiteSpace(query))
        //    {
        //        return await GetAllPatientsAsync(); // optional: return first 50 patients
        //    }

        //    query = query.ToLower();

        //    var patients = await _patientRepository.GetAll()
        //        .Where(p => p.FirstName.ToLower().Contains(query)
        //                 || p.LastName.ToLower().Contains(query)
        //                 || p.PatientCode.ToLower().Contains(query)
        //                 || p.Email.ToLower().Contains(query)
        //                 || p.PhoneNumber.ToLower().Contains(query))
        //        .OrderBy(p => p.FirstName)
        //        .Take(50) // optional limit
        //        .ToListAsync();

        //    return ObjectMapper.Map<List<PatientsDto>>(patients);
        //}

    }
}
