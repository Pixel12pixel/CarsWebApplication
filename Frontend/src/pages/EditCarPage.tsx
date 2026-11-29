import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Link, useNavigate, useParams } from "react-router-dom";

import CarForm from "../components/CarForm";
import Loading from "../components/Loading";
import type { CarFormValues } from "../models/CarFormValues";
import { queryKeys } from "../queries/queryKeys";
import { carService } from "../Services/carService";

export default function EditCarPage() {
    const { id } = useParams<{ id: string }>();
    const carId = id ?? "";
    const navigate = useNavigate();
    const queryClient = useQueryClient();

    const {
        data: car,
        isPending,
        isError,
        error,
    } = useQuery({
        queryKey: queryKeys.car(carId),
        queryFn: ({ signal }) => carService.getById(carId, signal),
        enabled: Boolean(id),
    });

    const updateMutation = useMutation({
        mutationFn: (values: CarFormValues) => carService.update(carId, values),
        onSuccess: async () => {
            await Promise.all([
                queryClient.invalidateQueries({ queryKey: queryKeys.cars }),
                queryClient.invalidateQueries({ queryKey: queryKeys.car(carId) }),
            ]);
            navigate(`/cars/${carId}`);
        },
    });

    if (!id) {
        return (
            <section>
                <h1>Błąd</h1>
                <p className="alert alert-danger">Brak identyfikatora samochodu.</p>
                <Link className="btn btn-secondary" to="/cars">Wróć do listy</Link>
            </section>
        );
    }

    if (isPending) {
        return <Loading message="Pobieranie danych samochodu..." />;
    }

    if (isError) {
        return (
            <section>
                <h1>Błąd</h1>
                <p className="alert alert-danger">{error.message}</p>
                <Link className="btn btn-secondary" to="/cars">Wróć do listy</Link>
            </section>
        );
    }

    if (!car) {
        return <p className="alert alert-danger">Nie znaleziono samochodu.</p>;
    }

    return (
        <section>
            <h1>Edytuj samochód</h1>
            {updateMutation.isError && (
                <p className="alert alert-danger">
                    {updateMutation.error.message}
                </p>
            )}
            <CarForm
                initialData={car}
                onSubmit={(values) => updateMutation.mutate(values)}
                submitText={updateMutation.isPending ? "Zapisywanie..." : "Zapisz zmiany"}
                isSubmitting={updateMutation.isPending}
            />
        </section>
    );
}
