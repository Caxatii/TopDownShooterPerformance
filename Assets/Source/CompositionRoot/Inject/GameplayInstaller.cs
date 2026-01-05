using System;
using Application.Services;
using Application.Systems;
using ContractInterfaces.Applicatiion.Services;
using ContractInterfaces.Applicatiion.Systems;
using ContractInterfaces.Domain.Factories;
using ContractInterfaces.Infrastructure.Services;
using Domain.Factories;
using Domain.Models;
using Domain.Services;
using Infrastructure.Entities;
using Infrastructure.Factories;
using Infrastructure.Services;
using Library.Storages;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CompositionRoot.Inject
{
    public class GameplayInstaller : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            var storageLocator = new StorageLocator();
            var idLocator = new IdLocator();
            
            IIdStorage entityStorage = idLocator.GetOrCreate(GameTags.Entities);
            IReadonlyStorage<Entity> healthStorage = storageLocator.GetOrCreateReadOnly<Entity>();
            
            builder.RegisterInstance(idLocator).As<IIdLocator>();
            builder.RegisterInstance(storageLocator).As<IStorageLocator>();
            
            builder.RegisterInstance(new IdFactory(entityStorage)).As<IIdFactory>();

            builder.Register<EntityFactory>(Lifetime.Singleton).As<IEntityFactory>();
            builder.Register<EntityService>(Lifetime.Singleton).As<IEntityService>();
            builder.Register<DamageService>(Lifetime.Singleton).As<IDamageService>();
            builder.Register<MovementSystem>(Lifetime.Singleton).As<IMovementSystem>().WithParameter(typeof(IIdStorage), entityStorage);
            builder.Register<MovementService>(Lifetime.Singleton).As<IMovementService>();
            builder.Register<MoveDirectionReaderService>(Lifetime.Singleton).As<IMoveDirectionReaderService>();
            
            builder.RegisterInstance(new PositionService(healthStorage,
                    idLocator.GetOrCreate(GameTags.ActiveEntities)))
                .As<IPositionService>();

        }
    }
}