using GMCHPatientImages.Framework.Utils;
using GMCHPatientImagesDtos.DTOs;
using GMCHPatientImagesFramework.Repositories.Interfaces;
using GMCHPatientImagesFramework.Services.Interfaces;
using GMCHPatientImagesFramework.Type;
using GMCHPatientImagesFramework.Utils;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace GMCHPatientImagesFramework.Services
{
    public class DoctorImagesSaveService : IDoctorImagesSaveService
    {
        private readonly AppSettings _appSettings;
        private IDoctorImagesSaveRepository _repository;

        public DoctorImagesSaveService(IDoctorImagesSaveRepository repository, IOptions<AppSettings> appsettings)
        {
            _appSettings = appsettings.Value;
            _repository = repository;
        }

        public async Task<ReturnObject<long>> InsertAsync(DoctorFaceImagesSaveDTO doctorFaceImagesSaveDTO)
        {
            try
            {
                // Common validation
                if (doctorFaceImagesSaveDTO.DoctorId <= 0)
                    throw new AppException("Invalid Doctor ID.");

                // Validate based on operation
                if (doctorFaceImagesSaveDTO.IsDoctorMobile)
                {
                    string mobileNo =
                        doctorFaceImagesSaveDTO.DoctorMobileNo?.Trim();

                    if (string.IsNullOrWhiteSpace(mobileNo) ||
                        mobileNo.Length != 10 ||
                        !mobileNo.All(c => c >= '0' && c <= '9'))
                    {
                        throw new AppException(
                            "Please enter a valid 10-digit mobile number.");
                    }

                    doctorFaceImagesSaveDTO.DoctorMobileNo = mobileNo;
                }
                else
                {
                    if (doctorFaceImagesSaveDTO.Images == null ||
                        !doctorFaceImagesSaveDTO.Images.Any())
                    {
                        throw new AppException(
                            "Please upload at least one image.");
                    }
                }

                // Create DataTable for both operations
                DataTable dt = new DataTable();

                dt.Columns.Add("ImageName", typeof(string));
                dt.Columns.Add("ImageFull", typeof(string));
                dt.Columns.Add("ContentType", typeof(string));
                dt.Columns.Add("FileSize", typeof(long));

                // Process images only when IsDoctorMobile is false
                if (!doctorFaceImagesSaveDTO.IsDoctorMobile)
                {
                    string subpath = "/doctorfaceimages";

                    string uploadPath = Path.Combine(
                        _appSettings.URL,
                        subpath.TrimStart('/')
                    );

                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    foreach (var image in doctorFaceImagesSaveDTO.Images)
                    {
                        if (string.IsNullOrWhiteSpace(image.ImageFull))
                            continue;

                        string base64 = image.ImageFull;

                        if (base64.Contains(","))
                        {
                            base64 = base64.Substring(
                                base64.IndexOf(",") + 1);
                        }

                        byte[] contents;

                        try
                        {
                            contents = Convert.FromBase64String(base64);
                        }
                        catch
                        {
                            throw new AppException(
                                $"Invalid base64 image: {image.ImageName}");
                        }

                        string extension = ".jpg";

                        switch (image.ContentType?.ToLower())
                        {
                            case "image/png":
                                extension = ".png";
                                break;

                            case "image/jpeg":
                            case "image/jpg":
                                extension = ".jpg";
                                break;

                            case "image/webp":
                                extension = ".webp";
                                break;

                            //default:
                            //    throw new AppException(
                            //        "Unsupported image format.");
                        }

                        string fileName =
                            $"doctor_{doctorFaceImagesSaveDTO.DoctorId}_{Guid.NewGuid()}{extension}";

                        string path = Path.Combine(uploadPath, fileName);

                        await File.WriteAllBytesAsync(path, contents);

                        dt.Rows.Add(
                            image.ImageName,
                            subpath + "/" + fileName,
                            image.ContentType,
                            contents.LongLength
                        );
                    }

                    // Ensure at least one valid image is available
                    if (dt.Rows.Count == 0)
                    {
                        throw new AppException(
                            "Please upload at least one valid image.");
                    }
                }

                // Common database call for both operations
                long response = await _repository.InsertBulkAsync(
                    doctorFaceImagesSaveDTO,
                    dt,
                    "@Images",
                    "dbo.DoctorImagesDetailTVP"
                );

                if (response <= 0)
                {
                    throw new AppException(
                        doctorFaceImagesSaveDTO.IsDoctorMobile
                            ? "Mobile number update failed."
                            : $"Image {StringConstants.SavedFailed}"
                    );
                }

                return new ReturnObject<long>
                {
                    Message = doctorFaceImagesSaveDTO.IsDoctorMobile
                        ? "Mobile number updated successfully."
                        : $"{dt.Rows.Count} Image(s) {StringConstants.SavedSuccess}",

                    ReturnValue = response,
                    Status = true,
                    Success = true
                };
            }
            catch (AppException ex)
            {
                Helper.WriteMsg(ex);

                return new ReturnObject<long>
                {
                    Message = ex.Message,
                    ReturnValue = -1,
                    Status = false,
                    Success = false
                };
            }
            catch (Exception ex)
            {
                Helper.WriteMsg(ex);

                return new ReturnObject<long>
                {
                    Message = "Details Exception",
                    ReturnValue = -1,
                    Status = false,
                    Success = false
                };
            }
        }
        public async Task<string> GetLocationName(string latitude, string longitude)
        {
            using (var client = new HttpClient())
            {
                var url = $"https://maps.googleapis.com/maps/api/geocode/json?latlng={latitude},{longitude}&key={_appSettings.GoogleAPIKey}";
                var response = await client.GetStringAsync(url);

                var json = JObject.Parse(response);

                var status = json["status"]?.ToString();
                if (status == "OK")
                {
                    var results = json["results"] as JArray;
                    var address = results?[0]?["formatted_address"]?.ToString();
                    return address ?? "Location not found";
                }
                else
                {
                    return $"Error: {status}";
                }
            }
        }
    }
}
