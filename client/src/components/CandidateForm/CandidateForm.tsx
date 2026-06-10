import React, { useState } from 'react';
import './CandidateForm.scss';
import { submitCandidate } from '../../services/candidateApi';

const CandidateForm: React.FC = () => {
    const [formData, setFormData] = useState({
        name: '',
        email: '',
        phone: '',
        location: ''
    });

    const [profilePhoto, setProfilePhoto] = useState<File | null>(null);
    const [resume, setResume] = useState<File | null>(null);

    const [successMessage, setSuccessMessage] = useState("");
    const [errorMessage, setErrorMessage] = useState("");

    const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        setFormData({ ...formData, [e.target.name]: e.target.value });
    };

    const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
        if (e.target.name === 'profilePhoto' && e.target.files) {
            setProfilePhoto(e.target.files[0]);
        } else if (e.target.name === 'resume' && e.target.files) {
            setResume(e.target.files[0]);
        }
    };

    const handleSubmit = async (
        e: React.FormEvent
    ) => {
        e.preventDefault();

        setSuccessMessage("");
        setErrorMessage("");

        try {
            // Phone Validation
            if (!/^[0-9]{10}$/.test(formData.phone)) {
                setErrorMessage(
                    "Phone number must be 10 digits"
                );
                return;
            }

            // Email Validation
            if (!/\S+@\S+\.\S+/.test(formData.email)) {
                setErrorMessage(
                    "Invalid email address"
                );
                return;
            }

            const payload = {
                name: formData.name,
                email: formData.email,
                phone: formData.phone,
                location: formData.location,

                profilePhoto: profilePhoto?.name || "",

                resumeFile: resume?.name || "",
            };

            const result =
                await submitCandidate(payload);

            setSuccessMessage(result);
            setFormData({
                name: '',
                email: '',
                phone: '',
                location: ''
            });
            setProfilePhoto(null);
            setResume(null);

        } catch (error: any) {
            setErrorMessage(error.message);
        }
    };

    return (
        <div className="form-wrapper">
            <div className="form-card">
                <div className="form-header">
                    <h2>Candidate Application</h2>
                    <p>Submit your details to start the application process.</p>
                </div>

                {successMessage && (
                    <div className="success-message">
                        {successMessage}
                    </div>
                )}

                {errorMessage && (
                    <div className="error-message">
                        {errorMessage}
                    </div>
                )}
                <form onSubmit={handleSubmit} className="modern-form">
                    <div className="input-row">
                        <div className="input-group">
                            <label>Full Name</label>
                            <input type="text" name="name" placeholder="John Doe" value={formData.name} onChange={handleChange} required />
                        </div>
                        <div className="input-group">
                            <label>Email Address</label>
                            <input type="email" name="email" placeholder="john@company.com" value={formData.email} onChange={handleChange} required />
                        </div>
                    </div>

                    <div className="input-row">
                        <div className="input-group">
                            <label>Phone Number</label>
                            <input type="tel" name="phone" placeholder="+1 (555) 000-0000" value={formData.phone} onChange={handleChange} required />
                        </div>
                        <div className="input-group">
                            <label>Location</label>
                            <input type="text" name="location" placeholder="City, Country" value={formData.location} onChange={handleChange} required />
                        </div>
                    </div>

                    <div className="file-upload-section">
                        <div className="file-group">
                            <label>Profile Photo</label>
                            <div className="file-drop-area">
                                <span>{profilePhoto ? profilePhoto.name : "Choose a JPG/PNG"}</span>
                                <input type="file" name="profilePhoto" accept="image/jpeg, image/png" onChange={handleFileChange} required />
                            </div>
                        </div>

                        <div className="file-group">
                            <label>Resume</label>
                            <div className="file-drop-area">
                                <span>{resume ? resume.name : "Upload PDF Document"}</span>
                                <input type="file" name="resume" accept=".pdf" onChange={handleFileChange} required />
                            </div>
                        </div>
                    </div>

                    <button type="submit" className="submit-btn">
                        Submit Application
                        <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
                            <line x1="5" y1="12" x2="19" y2="12"></line>
                            <polyline points="12 5 19 12 12 19"></polyline>
                        </svg>
                    </button>
                </form>
            </div>
        </div>
    );
};

export default CandidateForm;