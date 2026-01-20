import { createRouter, createWebHistory, type RouteRecordRaw} from "vue-router";
import Neo4jMain from "../components/Neo4jMain.vue";

const routes: Array<RouteRecordRaw> = [
    {
        path: "/",
        name: "Home",
        component: Neo4jMain
    },
];

const router = createRouter({
    history: createWebHistory(import.meta.env.BASE_URL),
    routes
});

export default router;