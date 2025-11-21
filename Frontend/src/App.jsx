import React, { useEffect, useState } from "react";

export default function App() {
  const [patients, setPatients] = useState([]);
  const [doctors, setDoctors] = useState([]);
  const [diseases, setDiseases] = useState([]);
  const [diseaseForm, setDiseaseForm] = useState({
    id: null,
    name: "",
    description: "",
  });

  // Load data from API
  useEffect(() => {
    fetch("/api/patients")
      .then((r) => r.json())
      .then(setPatients)
      .catch(console.error);

    fetch("/api/doctors")
      .then((r) => r.json())
      .then(setDoctors)
      .catch(console.error);

    fetch("/api/diseases")
      .then((r) => r.json())
      .then(setDiseases)
      .catch(console.error);
  }, []);

  // Handle disease upsert
  const handleDiseaseSubmit = async (e) => {
    e.preventDefault();
    try {
      await fetch("/api/diseases/upsert", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(diseaseForm),
      });
      // Refresh diseases list
      const ds = await fetch("/api/diseases").then((r) => r.json());
      setDiseases(ds);
      setDiseaseForm({ id: null, name: "", description: "" });
    } catch (err) {
      console.error(err);
    }
  };

  return (
    <div
      style={{
        display: "flex",
        justifyContent: "center",
        gap: 20,
        padding: 20,
        flexWrap: "wrap",
      }}
    >
      {/* Left column: Patients + Doctors */}
      <div style={{ flex: 1, minWidth: 300 }}>
        <h1>Patients</h1>
        <ul>
          {patients.map((p) => (
            <li key={p.id}>
              {p.fullName} — {new Date(p.birthDate).toLocaleDateString()} —
              Diseases: {p.diseases?.join(", ")}
            </li>
          ))}
        </ul>

        <h1>Doctors</h1>
        <ul>
          {doctors.map((d) => (
            <li key={d.id}>
              {d.fullName} — Specialty: {d.specialty}
            </li>
          ))}
        </ul>
      </div>

      {/* Right column: Diseases + Form */}
      <div style={{ flex: 1, minWidth: 300 }}>
        <h1>Diseases</h1>
        <ul>
          {diseases.map((d) => (
            <li key={d.id}>
              {d.name} {d.description ? `— ${d.description}` : ""}
            </li>
          ))}
        </ul>

        <h2>Upsert Disease</h2>
        <form
          onSubmit={handleDiseaseSubmit}
          style={{
            display: "flex",
            flexDirection: "column",
            gap: 10,
            borderRadius: 8,
          }}
        >
          <h3 style={{ marginBottom: 10 }}>Add / Update Disease</h3>
          <input
            type="number"
            placeholder="ID (optional)"
            value={diseaseForm.id ?? ""}
            onChange={(e) =>
              setDiseaseForm({
                ...diseaseForm,
                id: e.target.value ? Number(e.target.value) : null,
              })
            }
            style={{ padding: 8, borderRadius: 4 }}
          />
          <input
            type="text"
            placeholder="Name"
            value={diseaseForm.name}
            onChange={(e) =>
              setDiseaseForm({ ...diseaseForm, name: e.target.value })
            }
            required
            style={{ padding: 8, borderRadius: 4 }}
          />
          <input
            type="text"
            placeholder="Description"
            value={diseaseForm.description}
            onChange={(e) =>
              setDiseaseForm({
                ...diseaseForm,
                description: e.target.value,
              })
            }
            style={{ padding: 8, borderRadius: 4 }}
          />
          <button
            type="submit"
            style={{
              padding: 10,
              borderRadius: 4,
              border: "none",
              color: "white",
              fontWeight: "bold",
              cursor: "pointer",
              marginTop: 10,
            }}
          >
            Save
          </button>
        </form>
      </div>
    </div>
  );
}
