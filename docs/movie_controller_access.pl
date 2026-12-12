% Логіка доступу MovieController у вигляді Prolog-правил.
% Запуск: swipl -s movie_controller_access.pl -g run -t halt

% ---------- Принципали: назва, ролі, claim-и ----------
principal(anonymous, [], []).
principal(admin, [admin], [permission('movies.publish')]).
principal(manager, [manager], [permission('movies.publish')]).
principal(manager_no_claim, [manager], []).
principal(user, [user], []).

has_role(P, R) :- principal(P, Roles, _), memberchk(R, Roles).
has_claim(P, C) :- principal(P, _, Claims), memberchk(C, Claims).
authenticated(P) :- P \== anonymous.

% ---------- Політики (відповідають Policies.cs) ----------
can_manage_movies(P) :- has_role(P, manager).
can_manage_movies(P) :- has_role(P, admin).
can_publish(P) :- can_manage_movies(P), has_claim(P, permission('movies.publish')).
can_admin(P) :- has_role(P, admin).

satisfies(public, _).
satisfies(manage_movies, P) :- can_manage_movies(P).
satisfies(publish_movies, P) :- can_publish(P).
satisfies(admin_only, P) :- can_admin(P).

% ---------- Ендпоінти та їхня політика ----------
requires(get_movies, public).
requires(get_movie, public).
requires(search_movies, public).
requires(create_movie, manage_movies).
requires(update_movie, manage_movies).
requires(publish_movie, publish_movies).
requires(delete_movie, admin_only).

% Результат авторизації: ok | unauthorized (401) | forbidden (403)
access(E, P, ok) :-
    requires(E, Pol), satisfies(Pol, P).
access(E, P, unauthorized) :-
    requires(E, Pol), Pol \== public, \+ authenticated(P).
access(E, P, forbidden) :-
    requires(E, Pol), Pol \== public, authenticated(P), \+ satisfies(Pol, P).

% ---------- Стан фільмів і сеансів ----------
% movie(Id, IsPublished)
movie(1, true).
movie(2, false).
% upcoming_session(MovieId)
upcoming_session(1).

% Видимість фільму: публічні бачать лише опубліковані, менеджери бачать усі
visible(Id, _) :- movie(Id, true).
visible(Id, P) :- movie(Id, _), can_manage_movies(P).

% GET /api/Movie/movies/{id}: 404, якщо немає або не видно
get_movie_status(Id, P, 200) :- movie(Id, _), visible(Id, P), !.
get_movie_status(_, _, 404).

% PATCH /api/Movie/movies/{id}/publication
publish_status(Id, P, Code) :- access(publish_movie, P, A), publish_code(A, Id, Code).
publish_code(unauthorized, _, 401).
publish_code(forbidden, _, 403).
publish_code(ok, Id, 404) :- \+ movie(Id, _).
publish_code(ok, Id, 200) :- movie(Id, _).

% DELETE /api/Movie/movies/{id}
delete_status(Id, P, Code) :- access(delete_movie, P, A), delete_code(A, Id, Code).
delete_code(unauthorized, _, 401).
delete_code(forbidden, _, 403).
delete_code(ok, Id, 404) :- \+ movie(Id, _).
delete_code(ok, Id, 409) :- movie(Id, _), upcoming_session(Id).
delete_code(ok, Id, 204) :- movie(Id, _), \+ upcoming_session(Id).

% ---------- Журнал рішень (логування) ----------
:- dynamic audit/5.   % audit(Seq, Endpoint, Principal, Target, Code)
:- dynamic seq/1.
seq(0).

log_level(C, info) :- C < 400.
log_level(C, warn) :- C >= 400, C < 500.
log_level(C, error) :- C >= 500.

log_request(E, P, Target, Code) :-
    retract(seq(N)), N1 is N + 1, assertz(seq(N1)),
    assertz(audit(N1, E, P, Target, Code)),
    log_level(Code, Level),
    format("[~w] #~w ~w principal=~w target=~w code=~w~n", [Level, N1, E, P, Target, Code]).

% Обгортки ендпоінтів: обчислюють відповідь і записують її в журнал
request(get_movie, P, Id, Code) :-
    get_movie_status(Id, P, Code), log_request(get_movie, P, Id, Code).
request(publish_movie, P, Id, Code) :-
    publish_status(Id, P, Code), log_request(publish_movie, P, Id, Code).
request(delete_movie, P, Id, Code) :-
    delete_status(Id, P, Code), log_request(delete_movie, P, Id, Code).

% ---------- Перевірки ----------
expect(publish_status(2, anonymous, 401)).
expect(publish_status(2, user, 403)).
expect(publish_status(2, manager_no_claim, 403)).
expect(publish_status(2, manager, 200)).
expect(publish_status(2, admin, 200)).
expect(publish_status(99, admin, 404)).
expect(get_movie_status(2, anonymous, 404)).
expect(get_movie_status(2, manager, 200)).
expect(get_movie_status(1, anonymous, 200)).
expect(delete_status(1, admin, 409)).
expect(delete_status(2, admin, 204)).
expect(delete_status(2, manager, 403)).
expect(access(create_movie, manager_no_claim, ok)).
expect(access(create_movie, user, forbidden)).
expect(access(create_movie, anonymous, unauthorized)).

demo_requests([
    request(publish_movie, anonymous, 2, _),
    request(publish_movie, user, 2, _),
    request(publish_movie, manager, 2, _),
    request(get_movie, anonymous, 2, _),
    request(delete_movie, admin, 1, _),
    request(delete_movie, admin, 2, _)
]).

audit_trail :-
    format("~n== Журнал ==~n"),
    forall(audit(N, E, P, T, C),
           format("#~w ~w principal=~w target=~w code=~w~n", [N, E, P, T, C])).

run :-
    forall(expect(G),
           ( (call(G) -> R = 'PASS' ; R = 'FAIL'),
             format("~w  ~q~n", [R, G]) )),
    format("~n== Запити з журналом ==~n"),
    demo_requests(Reqs),
    forall(member(R, Reqs), ignore(call(R))),
    audit_trail.
