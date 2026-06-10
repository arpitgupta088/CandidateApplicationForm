export const submitCandidate = async (candidateData: any) => {

    const response = await fetch("http://localhost:5135/api/candidate", {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
        },
        body: JSON.stringify(candidateData),
        }
    );

    if (!response.ok) {
        throw new Error(await response.text());
    }

    return await response.text();
}