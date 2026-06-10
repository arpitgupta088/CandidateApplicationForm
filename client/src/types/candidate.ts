export interface Candidate {
    name: string;
    email: string;
    phone: string;
    location: string;
    profilePhoto: File | null;
    resumeFile: File | null;
}