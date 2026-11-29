import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { Link } from "react-router-dom";

import CarList from "../components/CarList";
import Loading from "../components/Loading";
import CarFilters from "../components/CarFilters";
import { queryKeys } from "../queries/queryKeys";
import { carService } from "../Services/carService";
import { useAuthStore } from "../store/useAuthStore";
import { useCarStore } from "../store/useCarStore";

export default function CarsPage() {
    const queryClient = useQueryClient();
    const user = useAuthStore((state) => state.user);
    const removeFavorite = useCarStore((state) => state.removeFavorite);

    const {
        data: cars = [],
        isPending,
        isError,
        error,
    } = useQuery({
        queryKey: queryKeys.cars,
        queryFn: ({ signal }) => carService.getAll(signal),
    });

    const deleteMutation = useMutation({
        mutationFn: (id: string) => carService.delete(id),
        onSuccess: async (_data, id) => {
            if (user) {
                removeFavorite(user.id, id);
            }
            await queryClient.invalidateQueries({ queryKey: queryKeys.cars });
        },
    });

    function handleDelete(id: string) {
        if (window.confirm("Czy na pewno chcesz usunąć ten samochód?")) {
            deleteMutation.mutate(id);
        }
    }

    if (isPending) {
        return <Loading message="Pobieranie samochodów..." />;
    }

    if (isError) {
        return (
            <section>
                <h1>Lista samochodów</h1>
                <p className="alert alert-danger">{error.message}</p>
            </section>
        );
    }

    return (
        <section>
            <div className="page-header">
                <h1>Lista samochodów</h1>
                <Link to="/cars/new" className="btn btn-primary">
                    Dodaj samochód
                </Link>
            </div>

            {deleteMutation.isError && (
                <p className="alert alert-danger">
                    {deleteMutation.error.message}
                </p>
            )}

            <CarFilters />
            {cars.length === 0 ? (
                <p>Brak samochodów w bazie danych.</p>
            ) : (
                <CarList cars={cars} onDelete={handleDelete} />
            )}
        </section>
    );
}
