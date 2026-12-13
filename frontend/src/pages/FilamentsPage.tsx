import { useQuery } from "@tanstack/react-query";
import { api } from "../api/client";
import { AddFilamentForm } from "../components/AddFilamentForm";
import { euro } from "../utils/format";
import { Link } from "react-router";
export function FilamentsPage() {
    const { data: filaments, isPending, isError, error } = useQuery({
        queryKey: ['filaments'],
        queryFn: api.getFilaments,
    });

    if (isPending) return <p aria-busy="true">Loading Filaments...</p>;
    if (isError) return <p>Could not load filaments: {error.message}</p>;

    return (
        <section>
            <h2>Filaments</h2>
            <table>
                <thead>
                    <tr>
                        <th>Brand</th>
                        <th>Color</th>
                        <th>Material</th>
                        <th>Remaining</th>
                        <th>Price / kg</th>
                    </tr>
                </thead>
                <tbody>
                    {filaments.map((f) => (
                        <tr key={f.id}>
                            <td><Link to={`/filaments/${f.id}`}>{f.brand}</Link></td>
                            <td>{f.color}</td>
                            <td>{f.material}</td>
                            <td><progress value={f.remainingWeightGrams} max={f.spoolWeightGrams} />
                                {Math.round(f.remainingWeightGrams)} / {f.spoolWeightGrams} g
                                {f.isLow && <mark> Low stock</mark>}
                            </td>
                            <td>{euro.format(f.pricePerKg)}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
            <AddFilamentForm />
        </section>
    );
}