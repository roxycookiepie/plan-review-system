using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Web;
using System.Threading.Tasks;
using System.Threading;
using AI.Models;
using Newtonsoft.Json;
using System.IO;
using System.Text;

namespace AI
{
    public class AgileDDApi
    {
        public LogFile logFile;
        private static readonly string _apiToken = System.Configuration.ConfigurationManager.AppSettings["agileddToken"];
        private static readonly string _apiBaseUrl = "https://app.agiledd.ai/api/";

        public AgileDDApi(LogFile lf)
        {
            logFile = lf;
        }

        public async Task<AgileDDApiResponse<List<AgileDDValues>>> ReadValuesAsync(int documentId)
        {
            var url = $"{_apiBaseUrl}values?document_id={documentId}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var results = JsonConvert.DeserializeObject<List<AgileDDValues>>(content);
                        return new AgileDDApiResponse<List<AgileDDValues>>
                        {
                            Success = true,
                            Content = results,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error deserializing response: {ex.Message}");
                        return new AgileDDApiResponse<List<AgileDDValues>>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error deserializing response: {ex.Message}"
                        };
                    }
                }
                else
                {
                    logFile.MyLogFile($"Error: {response.StatusCode}");
                    return new AgileDDApiResponse<List<AgileDDValues>>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = $"Error: {response.StatusCode}"
                    };
                }
            }
        }

        public async Task<AgileDDApiResponse<List<AgileDDValues>>> ReadValuesAsync(int documentId, int pageNumber)
        {
            var url = $"{_apiBaseUrl}values?document_id={documentId}&page_number={pageNumber}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var results = JsonConvert.DeserializeObject<List<AgileDDValues>>(content);
                        return new AgileDDApiResponse<List<AgileDDValues>>
                        {
                            Success = true,
                            Content = results,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error deserializing response: {ex.Message}");
                        return new AgileDDApiResponse<List<AgileDDValues>>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error deserializing response: {ex.Message}"
                        };
                    }
                }
                else
                {
                    logFile.MyLogFile($"Error: {response.StatusCode}");
                    return new AgileDDApiResponse<List<AgileDDValues>>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = $"Error: {response.StatusCode}"
                    };
                }
            }
        }

        public async Task<AgileDDApiResponse<List<AgileDDValues>>> ReadValuesAsync(int documentId, int pageNumber, int attributeId)
        {
            var url = $"{_apiBaseUrl}values?document_id={documentId}&page_number={pageNumber}&attribute_id={attributeId}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var results = JsonConvert.DeserializeObject<List<AgileDDValues>>(content);
                        return new AgileDDApiResponse<List<AgileDDValues>>
                        {
                            Success = true,
                            Content = results,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error deserializing response: {ex.Message}");
                        return new AgileDDApiResponse<List<AgileDDValues>>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error deserializing response: {ex.Message}"
                        };
                    }
                }
                else
                {
                    logFile.MyLogFile($"Error: {response.StatusCode}");
                    return new AgileDDApiResponse<List<AgileDDValues>>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = $"Error: {response.StatusCode}"
                    };
                }
            }
        }
        /// <summary>
        /// Reads all text from a specific page using the page text API endpoint.
        /// Returns the raw text content from the page.
        /// </summary>
        /// <param name="documentId">The document ID</param>
        /// <param name="pageNumber">The page number to read text from</param>
        /// <returns>Response containing the page text</returns>
        public async Task<AgileDDApiResponse<string>> ReadPageTextAsync(int documentId, int pageNumber)
        {
            var url = $"{_apiBaseUrl}documents/{documentId}/pages/{pageNumber}/text";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        // The API returns plain text, so we just return it as-is
                        return new AgileDDApiResponse<string>
                        {
                            Success = true,
                            Content = content,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error reading page text: {ex.Message}");
                        return new AgileDDApiResponse<string>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error reading page text: {ex.Message}"
                        };
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    logFile.MyLogFile($"Error reading page text for document {documentId}, page {pageNumber}: {response.StatusCode}, Response: {errorContent}");
                    return new AgileDDApiResponse<string>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = $"Error: {response.StatusCode}. Details: {errorContent}"
                    };
                }
            }
        }

        public async Task<string> GetTextFromBoxAsync(int documentId, int pageNumber, List<Position> positions)
        {
            var url = $"{_apiBaseUrl}values/text_from_box?document_id={documentId}&page_number={pageNumber}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);

                var payload = JsonConvert.SerializeObject(positions[0]);
                var content = new StringContent(payload, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    var respContent = await response.Content.ReadAsStringAsync();
                    return respContent.Trim('"');
                }
                else
                {
                    logFile.MyLogFile($"Error in GetTextFromBoxAsync for document {documentId} page {pageNumber}: {response.StatusCode}");
                    return null;
                }
            }
        }

        public async Task<int?> GetBatchIdBySearchFilterAsync(string searchFilter)
        {
            if (searchFilter == "Plan")
            {
                searchFilter = "PlanSets";
            }
            if (searchFilter == "Transportation")
            {
                searchFilter = "Transportation";
            }
            var url = $"{_apiBaseUrl}batches/?search_filter={Uri.EscapeDataString(searchFilter) + "-Prod"}";
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var batchList = JsonConvert.DeserializeObject<AgileDDBatchListResponse>(content);
                    var batch = batchList?.items?.FirstOrDefault();
                    return batch?.id;
                }
                else
                {
                    logFile.MyLogFile($"Error fetching batch: {response.StatusCode}");
                    return null;
                }
            }
        }

        public async Task<AgileDDApiResponse<DocumentUploadResponse>> UploadFileToBatchAsync(string searchFilter, Stream fileStream, string fileName)
        {
            int? batchId = await GetBatchIdBySearchFilterAsync(searchFilter);
            if (batchId == null)
            {
                return new AgileDDApiResponse<DocumentUploadResponse>
                {
                    Success = false,
                    Content = null,
                    ErrorMessage = $"No batch found for search filter '{searchFilter}'."
                };
            }

            var url = $"{_apiBaseUrl}batches/{batchId}/upload";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);

                using (var content = new MultipartFormDataContent())
                {
                    using (var streamContent = new StreamContent(fileStream))
                    {
                        var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
                        string contentType = GetContentType(fileExtension);
                        streamContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);

                        content.Add(streamContent, "files", fileName);

                        // For Transportation, add attribute_ids to the form data
                        if (searchFilter.Equals("Transportation", StringComparison.OrdinalIgnoreCase))
                        {
                            // Sheet Index (2449) , Sheet Title (2462) and Title Block Detail Section (2543)
                            var attributeIds = new int[] { 2449, 2462, 2543 };
                            foreach (var id in attributeIds)
                            {
                                content.Add(new StringContent(id.ToString()), "attribute_ids");
                            }

                            logFile.MyLogFile($"Uploading Transportation document with filtered attributes: Sheet Index (2449), Sheet Title (2462), Title Block Detail Section (2543)");
                        }

                        var response = await client.PostAsync(url, content);

                        if (response.IsSuccessStatusCode)
                        {
                            var responseContent = await response.Content.ReadAsStringAsync();
                            try
                            {
                                var result = JsonConvert.DeserializeObject<DocumentUploadResponse>(responseContent);
                                return new AgileDDApiResponse<DocumentUploadResponse>
                                {
                                    Success = true,
                                    Content = result,
                                    ErrorMessage = null
                                };
                            }
                            catch (Exception ex)
                            {
                                logFile.MyLogFile($"Error deserializing upload response: {ex.Message}");
                                return new AgileDDApiResponse<DocumentUploadResponse>
                                {
                                    Success = false,
                                    Content = null,
                                    ErrorMessage = $"Error deserializing response: {ex.Message}"
                                };
                            }
                        }
                        else
                        {
                            var errorContent = await response.Content.ReadAsStringAsync();
                            logFile.MyLogFile($"Error uploading file to batch {batchId}: {response.StatusCode}, Response: {errorContent}");
                            return new AgileDDApiResponse<DocumentUploadResponse>
                            {
                                Success = false,
                                Content = null,
                                ErrorMessage = $"Error: {response.StatusCode}. Details: {errorContent}"
                            };
                        }
                    }
                }
            }
        }

        public async Task<AgileDDApiResponse<string>> ProcessDocumentAsync(int documentId)
        {
            var url = $"{_apiBaseUrl}documents/{documentId}/process";
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.PostAsync(url, null);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var jobResponse = JsonConvert.DeserializeObject<DocumentProcessingResponse>(content);
                        return new AgileDDApiResponse<string>
                        {
                            Success = true,
                            Content = jobResponse.job_id,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error deserializing processing response: {ex.Message}");
                        return new AgileDDApiResponse<string>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error deserializing response: {ex.Message}"
                        };
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    logFile.MyLogFile($"Error processing document {documentId}: {response.StatusCode}, Response: {errorContent}");
                    return new AgileDDApiResponse<string>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = errorContent
                    };
                }
            }
        }
        public async Task<AgileDDApiResponse<string>> ProcessTransportationDocumentAsync(int documentId)
        {
            var url = $"{_apiBaseUrl}documents/{documentId}/process";

            // Sheet Index (2449), Sheet Title (2462), and Title Block Detail Section (2543)
            var attributeIds = new int[] { 2449, 2462, 2543 };

            var requestBody = new
            {
                attribute_ids = attributeIds
            };

            var payload = JsonConvert.SerializeObject(requestBody);
            var content = new StringContent(payload, Encoding.UTF8, "application/json");

            logFile.MyLogFile($"Processing Transportation document {documentId} with filtered attributes: Sheet Index (2449), Sheet Title (2462), Title Block Detail Section (2543)");

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var jobResponse = JsonConvert.DeserializeObject<DocumentProcessingResponse>(responseContent);
                        return new AgileDDApiResponse<string>
                        {
                            Success = true,
                            Content = jobResponse.job_id,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error deserializing processing response: {ex.Message}");
                        return new AgileDDApiResponse<string>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error deserializing response: {ex.Message}"
                        };
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    logFile.MyLogFile($"Error processing Transportation document {documentId}: {response.StatusCode}, Response: {errorContent}");
                    return new AgileDDApiResponse<string>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = errorContent
                    };
                }
            }
        }

        public async Task<string> CheckJobStatusAsync(string jobId)
        {
            var url = $"{_apiBaseUrl}jobs/{jobId}/status";
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return content.Trim('"').ToLowerInvariant();
                }
                else
                {
                    logFile.MyLogFile($"Error checking job status for {jobId}: {response.StatusCode}");
                    return null;
                }
            }
        }

        public async Task<string> CheckDocumentJobStatusAsync(string jobId)
        {
            var url = $"{_apiBaseUrl}documents/status/{jobId}";
            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    return content.Trim('"').ToLowerInvariant();
                }
                else
                {
                    logFile.MyLogFile($"Error checking job status for {jobId}: {response.StatusCode}");
                    return null;
                }
            }
        }

        public async Task<AgileDDApiResponse<DocumentSearchResponse>> SearchDocumentAsync(int documentId, string searchText)
        {
            string searchQuery = $"\"{searchText}\"";
            var url = $"{_apiBaseUrl}documents/{documentId}/search?search_text={Uri.EscapeDataString(searchQuery)}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var result = JsonConvert.DeserializeObject<DocumentSearchResponse>(content);
                        return new AgileDDApiResponse<DocumentSearchResponse>
                        {
                            Success = true,
                            Content = result,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error deserializing search response: {ex.Message}");
                        return new AgileDDApiResponse<DocumentSearchResponse>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error deserializing response: {ex.Message}"
                        };
                    }
                }
                else
                {
                    logFile.MyLogFile($"Error: {response.StatusCode}");
                    return new AgileDDApiResponse<DocumentSearchResponse>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = $"Error: {response.StatusCode}"
                    };
                }
            }
        }

        public async Task<AgileDDApiResponse<DocumentSearchResponse>> SearchDocumentAsync(int documentId, List<string> searchTerms)
        {
            var allResults = new List<DocumentSearchResult>();

            foreach (var searchTerm in searchTerms)
            {
                var searchResponse = await SearchDocumentAsync(documentId, searchTerm);

                if (searchResponse.Success && searchResponse.Content?.results != null)
                {
                    allResults.AddRange(searchResponse.Content.results);
                }
            }

            return new AgileDDApiResponse<DocumentSearchResponse>
            {
                Success = true,
                Content = new DocumentSearchResponse
                {
                    results = allResults.Distinct().ToList(),
                    next_page = 0
                },
                ErrorMessage = null
            };
        }

        public async Task<byte[]> GetCroppedImageAsync(int documentId, int pageNumber, double left, double top, double width, double height)
        {
            var url = $"{_apiBaseUrl}documents/{documentId}/pages/{pageNumber}/image_crop" +
                $"?left={left}&top={top}&width={width}&height={height}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);

                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    var ct = response.Content.Headers.ContentType?.ToString() ?? "(none)";
                    var len = response.Content.Headers.ContentLength?.ToString() ?? "(unknown)";
                    logFile.MyLogFile($"Cropped image headers: Content-Type={ct}, Content-Length={len}");

                    var imageBytes = await response.Content.ReadAsByteArrayAsync();
                    logFile.MyLogFile($"Successfully retrieved cropped image from document {documentId}, page {pageNumber}");
                    return imageBytes;
                }
                else
                {
                    logFile.MyLogFile($"Error getting cropped image from document {documentId}, page {pageNumber}: {response.StatusCode}");
                    return null;
                }
            }
        }

        private string GetContentType(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".pdf":
                    return "application/pdf";
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".tiff":
                case ".tif":
                    return "image/tiff";
                case ".doc":
                    return "application/msword";
                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                default:
                    return "application/octet-stream";
            }
        }

        // =========================================================
        //  Crop OCR + Table Segmentation METHODS
        // =========================================================

        /// <summary>
        /// Upload raw bytes directly to a batch by ID (used by CropAndInferenceTableAsync).
        /// </summary>
        /// <summary>
        /// Upload raw bytes directly to a batch by ID with improved naming based on original document.
        /// </summary>
        public async Task<AgileDDApiResponse<DocumentUploadResponse>> UploadFileToBatchAsync(int batchId, byte[] imageBytes, string fileName, int? originalDocumentId = null, int counter = 1)
        {
            var url = $"{_apiBaseUrl}batches/{batchId}/upload";

            // If originalDocumentId is provided, fetch the original filename
            if (originalDocumentId.HasValue)
            {
                try
                {
                    // Get document metadata to retrieve original filename
                    var docMetadataUrl = $"{_apiBaseUrl}documents/{originalDocumentId.Value}";
                    using (var metadataClient = new HttpClient())
                    {
                        metadataClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);
                        var metadataResponse = await metadataClient.GetAsync(docMetadataUrl);

                        if (metadataResponse.IsSuccessStatusCode)
                        {
                            var metadataContent = await metadataResponse.Content.ReadAsStringAsync();
                            var metadata = JsonConvert.DeserializeObject<DocumentMetadata>(metadataContent);

                            if (metadata != null && !string.IsNullOrEmpty(metadata.filename))
                            {
                                // Extract name without extension and get current extension
                                string originalNameWithoutExt = Path.GetFileNameWithoutExtension(metadata.filename);
                                string fileExtension = Path.GetExtension(fileName); // Use the extension from the cropped image

                                // Build new filename: originalName_croppedImage1.png
                                fileName = $"{originalNameWithoutExt}_croppedImage{counter}{fileExtension}";
                                logFile.MyLogFile($"Renamed cropped image to: {fileName}");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    logFile.MyLogFile($"Warning: Could not fetch original document metadata: {ex.Message}. Using default filename.");
                    // Continue with the provided fileName if metadata fetch fails
                }
            }

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);

                using (var content = new MultipartFormDataContent())
                {
                    var byteContent = new ByteArrayContent(imageBytes);
                    var fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
                    string contentType = GetContentType(fileExtension);
                    byteContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                    content.Add(byteContent, "files", fileName);

                    var response = await client.PostAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        try
                        {
                            var result = JsonConvert.DeserializeObject<DocumentUploadResponse>(responseContent);
                            return new AgileDDApiResponse<DocumentUploadResponse>
                            {
                                Success = true,
                                Content = result,
                                ErrorMessage = null
                            };
                        }
                        catch (Exception ex)
                        {
                            logFile.MyLogFile($"Error deserializing upload response: {ex.Message}");
                            return new AgileDDApiResponse<DocumentUploadResponse>
                            {
                                Success = false,
                                Content = null,
                                ErrorMessage = $"Error deserializing response: {ex.Message}"
                            };
                        }
                    }
                    else
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        logFile.MyLogFile($"Error uploading file to batch {batchId}: {response.StatusCode}, Response: {errorContent}");
                        return new AgileDDApiResponse<DocumentUploadResponse>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error: {response.StatusCode}. Details: {errorContent}"
                        };
                    }
                }
            }
        }

        public async Task<string> WaitForJobAsync(string jobId, int pollIntervalSeconds = 1, int timeoutSeconds = 300)
        {
            var deadline = DateTime.UtcNow.AddSeconds(timeoutSeconds);
            string status;

            do
            {
                await Task.Delay(TimeSpan.FromSeconds(pollIntervalSeconds));
                status = await CheckJobStatusAsync(jobId);

                if (status == null)
                {
                    return null;
                }
            }
            while ((status == "in_progress" || status == "pending") && DateTime.UtcNow < deadline);

            if (DateTime.UtcNow >= deadline)
            {
                logFile.MyLogFile($"Job {jobId} timed out after {timeoutSeconds}s.");
            }

            return status;
        }

        public async Task<AgileDDApiResponse<AgileDDValueCreateResponse>> CreateValueAsync(AgileDDValueCreateRequest request)
        {
            var url = $"{_apiBaseUrl}values/";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);

                var payload = JsonConvert.SerializeObject(request);
                var body = new StringContent(payload, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, body);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var result = JsonConvert.DeserializeObject<AgileDDValueCreateResponse>(content);
                        return new AgileDDApiResponse<AgileDDValueCreateResponse>
                        {
                            Success = true,
                            Content = result,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error deserializing create-value response: {ex.Message}");
                        return new AgileDDApiResponse<AgileDDValueCreateResponse>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error deserializing response: {ex.Message}"
                        };
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    logFile.MyLogFile($"Error creating value: {response.StatusCode}, Response: {errorContent}");
                    return new AgileDDApiResponse<AgileDDValueCreateResponse>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = $"Error: {response.StatusCode}. Details: {errorContent}"
                    };
                }
            }
        }

        public async Task<AgileDDApiResponse<string>> SegmentTableAsync(int valueId, string segmentationType = "AZURE")
        {
            var url = $"{_apiBaseUrl}values/{valueId}/tables/segment?segmentation_type={segmentationType}";

            using (var client = new HttpClient())
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiToken);

                var response = await client.PostAsync(url, null);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    try
                    {
                        var jobResponse = JsonConvert.DeserializeObject<DocumentProcessingResponse>(content);
                        return new AgileDDApiResponse<string>
                        {
                            Success = true,
                            Content = jobResponse.job_id,
                            ErrorMessage = null
                        };
                    }
                    catch (Exception ex)
                    {
                        logFile.MyLogFile($"Error deserializing segment response: {ex.Message}");
                        return new AgileDDApiResponse<string>
                        {
                            Success = false,
                            Content = null,
                            ErrorMessage = $"Error deserializing response: {ex.Message}"
                        };
                    }
                }
                else
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    logFile.MyLogFile($"Error segmenting table for value {valueId}: {response.StatusCode}, Response: {errorContent}");
                    return new AgileDDApiResponse<string>
                    {
                        Success = false,
                        Content = null,
                        ErrorMessage = $"Error: {response.StatusCode}. Details: {errorContent}"
                    };
                }
            }
        }

        public async Task<List<int>> CropAndInferenceTableAsync(
            int documentId,
            int visualAttributeId,
            int tableAttributeId,
            int batchId,
            string segmentationType = "AZURE",
            CancellationToken ct = default(CancellationToken))
        {
            var croppedDocumentIds = new List<int>();

            try
            {
                logFile.MyLogFile($"Starting CropAndInferenceTableAsync for document {documentId}, visualAttr={visualAttributeId}, tableAttr={tableAttributeId}");

                // Get all values for the visual attribute
                var valuesResp = await ReadValuesAsync(documentId);
                if (!valuesResp.Success || valuesResp.Content == null)
                {
                    logFile.MyLogFile($"Failed to read values: {valuesResp.ErrorMessage}");
                    return croppedDocumentIds;
                }

                var visualValues = valuesResp.Content
                    .Where(v => v.attribute_id == visualAttributeId && v.position != null && v.position.Any())
                    .ToList();

                logFile.MyLogFile($"Found {visualValues.Count} visual attribute instances to crop");

                int counter = 1; // Initialize counter for cropped images
                foreach (var visualValue in visualValues)
                {
                    if (ct.IsCancellationRequested) break;

                    int pageNum = visualValue.page_number;
                    var pos = visualValue.position[0];

                    logFile.MyLogFile($"Processing page {pageNum}, position: L={pos.left:F2}, T={pos.top:F2}, W={pos.width:F2}, H={pos.height:F2}");

                    // Crop the image
                    byte[] croppedBytes = await GetCroppedImageAsync(documentId, pageNum, pos.left, pos.top, pos.width, pos.height);
                    if (croppedBytes == null || croppedBytes.Length == 0)
                    {
                        logFile.MyLogFile($"Failed to crop image for page {pageNum}");
                        continue;
                    }

                    // Upload the cropped image to the batch with original document naming
                    string croppedFilename = $"doc{documentId}_page{pageNum}_crop.png"; // Fallback name
                    var uploadResp = await UploadFileToBatchAsync(batchId, croppedBytes, croppedFilename, documentId, counter);
                    if (!uploadResp.Success || uploadResp.Content?.documents == null || !uploadResp.Content.documents.Any())
                    {
                        logFile.MyLogFile($"Failed to upload cropped image: {uploadResp.ErrorMessage}");
                        continue;
                    }

                    counter++; // Increment counter for next cropped image

                    int croppedDocId = uploadResp.Content.documents[0].id;
                    croppedDocumentIds.Add(croppedDocId); // Track the cropped document ID
                    logFile.MyLogFile($"Uploaded cropped image as document {croppedDocId}");

                    // Wait for upload job to finish
                    string uploadJobId = uploadResp.Content.job_id;
                    string uploadStatus = await WaitForJobAsync(uploadJobId, pollIntervalSeconds: 2, timeoutSeconds: 120);
                    logFile.MyLogFile($"Upload job {uploadJobId} finished with status: {uploadStatus}");

                    // Create a full-page table box
                    var createReq = new AgileDDValueCreateRequest
                    {
                        document_id = croppedDocId,
                        page_number = 1,
                        attribute_id = tableAttributeId,
                        position = new List<Position>
                {
                    new Position { left = 1.0, top = 1.0, width = 99.0, height = 99.0 }
                },
                        unit_id = null,
                        custom_data = null,
                        data = null,
                        classifications = new List<AgileDDClassification>
                {
                    new AgileDDClassification { data = "table", confidence_score = null }
                },
                        status = "correct"
                    };

                    var createResp = await CreateValueAsync(createReq);
                    if (!createResp.Success || createResp.Content == null)
                    {
                        logFile.MyLogFile($"Failed to create table value: {createResp.ErrorMessage}");
                        continue;
                    }

                    int valueId = createResp.Content.id;
                    logFile.MyLogFile($"Created table value {valueId} on cropped doc {croppedDocId}");

                    // Trigger table segmentation
                    var segmentResp = await SegmentTableAsync(valueId, segmentationType);
                    if (!segmentResp.Success)
                    {
                        logFile.MyLogFile($"Failed to trigger segmentation: {segmentResp.ErrorMessage}");
                        continue;
                    }

                    string segmentJobId = segmentResp.Content;
                    logFile.MyLogFile($"Triggered segmentation job {segmentJobId}, waiting for completion...");

                    string segmentStatus = await WaitForJobAsync(segmentJobId, pollIntervalSeconds: 3, timeoutSeconds: 300);
                    logFile.MyLogFile($"Segmentation job {segmentJobId} finished with status: {segmentStatus}");
                }

                logFile.MyLogFile($"CropAndInferenceTableAsync completed. Created {croppedDocumentIds.Count} cropped documents.");
                return croppedDocumentIds;
            }
            catch (Exception ex)
            {
                logFile.MyLogFile($"Error in CropAndInferenceTableAsync: {ex.Message}");
                return croppedDocumentIds;
            }
        }

        public class AgileDDApiResponse<T>
        {
            public bool Success { get; set; }
            public T Content { get; set; }
            public string ErrorMessage { get; set; }
        }

        public class AgileDDValueCreateRequest
        {
            public int document_id { get; set; }
            public int page_number { get; set; }
            public int attribute_id { get; set; }
            public List<Position> position { get; set; }
            public int? unit_id { get; set; }
            public object custom_data { get; set; }
            public object data { get; set; }
            public List<AgileDDClassification> classifications { get; set; }
            public string status { get; set; }
        }

        public class AgileDDClassification
        {
            public string data { get; set; }
            public double? confidence_score { get; set; }
        }

        public class AgileDDValueCreateResponse
        {
            public int id { get; set; }
        }
    }
}