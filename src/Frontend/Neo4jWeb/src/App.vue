<template>
  <header>
    <nav>
      <router-link to="/">Neo4j</router-link>
    </nav>
  </header> 

  <main>
    <router-view />
  </main>
</template>

<style scoped>
header {
  position: sticky;
  top: 0;
  line-height: 1.5;
  width: 100%;
}

.logo {
  display: block;
  margin: 0 auto 2rem;
}

</style>
